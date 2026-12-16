using System.Collections;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Drops Stage 6's hidden golden key from the ceiling fan onto a visible table surface once triggered.
    /// Guarantees the key drops only once.
    /// </summary>
    public class DroppingKeyController : MonoBehaviour
    {
        [SerializeField] private KeyItem targetKey;
        [SerializeField] private Vector3 dropStartPos;
        [SerializeField] private Vector3 dropLandPos;
        [SerializeField] private float dropDuration = 0.72f;

        private bool hasDropped;

        public bool HasDropped => hasDropped;

        public void ConfigureDrop(KeyItem key, Vector3 startPos, Vector3 landPos)
        {
            targetKey = key;
            dropStartPos = startPos;
            dropLandPos = landPos;
            if (targetKey != null)
            {
                targetKey.transform.position = startPos;
                targetKey.SetRevealed(false);
            }
        }

        public void TriggerDropOnce()
        {
            if (hasDropped || targetKey == null) return;
            hasDropped = true;
            StartCoroutine(DropRoutine());
        }

        private IEnumerator DropRoutine()
        {
            targetKey.transform.position = dropStartPos;
            targetKey.SetRevealed(true);
            // Disable collider mid-flight until landed
            foreach (Collider c in targetKey.GetComponentsInChildren<Collider>(true)) c.enabled = false;

            float t = 0f;
            while (t < dropDuration)
            {
                t += Time.deltaTime;
                float u = Mathf.Clamp01(t / dropDuration);
                float ease = u * u;
                Vector3 pos = Vector3.Lerp(dropStartPos, dropLandPos, ease);
                if (u > 0.78f)
                {
                    // Small bounce on table impact
                    float bu = (u - 0.78f) / 0.22f;
                    pos.y += Mathf.Sin(bu * Mathf.PI) * 0.06f;
                }
                targetKey.transform.position = pos;
                targetKey.transform.Rotate(Vector3.up, 260f * Time.deltaTime, Space.World);
                yield return null;
            }

            targetKey.transform.position = dropLandPos;
            targetKey.transform.rotation = Quaternion.Euler(0f, 35f, 0f);
            foreach (Collider c in targetKey.GetComponentsInChildren<Collider>(true)) c.enabled = true;

            AudioManager.Instance?.PlaySfx(SfxType.KeyDrop);
            UIManager.Instance?.ShowToast("A Golden Key fell onto the table!", false);
        }
    }
}
