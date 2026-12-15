using System.Collections;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Represents a hidden key placed in the 3D scene. Must be discovered and collected manually.
    /// </summary>
    public class KeyItem : InteractiveObject
    {
        [Header("Key Definition")]
        [SerializeField] private string keyId = "key_stage1_vase";
        [SerializeField] private Sprite keyIcon;
        [SerializeField] private Color keyTint = Color.white;
        [SerializeField] private bool gentleGlint = true;

        private bool collected;
        private float glintPhase;

        public string KeyId => keyId;
        public override string ActionLabel => $"Pick Up {objectName}";

        public void ConfigureKey(string id, string displayName, string description, Sprite icon, Color tint, float interactDist = 3.2f)
        {
            keyId = id;
            objectName = displayName;
            actionLabel = $"Pick Up {displayName}";
            inspectDescription = description;
            keyIcon = icon;
            keyTint = tint;
            canInspect = false;
            maxInteractDistance = interactDist;
        }

        private void Update()
        {
            if (collected || !gentleGlint) return;
            glintPhase += Time.deltaTime * 2.2f;
            float pulse = 0.04f + 0.06f * (0.5f + 0.5f * Mathf.Sin(glintPhase));
            ApplyHighlight(keyTint * pulse);
        }

        public override void Interact(InteractionManager manager)
        {
            if (collected) return;
            if (InventoryManager.Instance == null) return;

            KeyData data = new KeyData
            {
                keyId = keyId,
                displayName = objectName,
                description = inspectDescription,
                icon = keyIcon,
                tintColor = keyTint,
                isUsed = false
            };

            if (InventoryManager.Instance.AddKey(data))
            {
                collected = true;
                if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(SfxType.PickupKey);
                if (UIManager.Instance != null)
                {
                    UIManager.Instance.ShowToast($"Collected: {objectName}", false);
                }
                StartCoroutine(PickupAnimationRoutine());
            }
        }

        private IEnumerator PickupAnimationRoutine()
        {
            Collider[] cols = GetComponentsInChildren<Collider>();
            for (int i = 0; i < cols.Length; i++) cols[i].enabled = false;

            Vector3 startPos = transform.position;
            Vector3 startScale = transform.localScale;
            float t = 0f;
            const float dur = 0.25f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float u = Mathf.Clamp01(t / dur);
                transform.position = startPos + Vector3.up * (0.25f * u);
                transform.Rotate(Vector3.up, 360f * Time.deltaTime, Space.World);
                transform.localScale = startScale * (1f - u * 0.85f);
                yield return null;
            }
            gameObject.SetActive(false);
        }
    }
}
