using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Slow atmospheric camera orbit for the Main Menu 3D room backdrop.
    /// </summary>
    public class MenuCameraOrbit : MonoBehaviour
    {
        [SerializeField] private Vector3 lookTarget = new Vector3(0f, 1.15f, 0.5f);
        [SerializeField] private float orbitSpeed = 4.5f;
        [SerializeField] private float radius = 2.8f;
        [SerializeField] private float height = 1.75f;

        private float angle;

        private void Update()
        {
            angle += orbitSpeed * Time.unscaledDeltaTime;
            float rad = angle * Mathf.Deg2Rad;
            Vector3 pos = lookTarget + new Vector3(Mathf.Sin(rad) * radius, height - lookTarget.y, Mathf.Cos(rad) * radius);
            transform.position = pos;
            transform.LookAt(lookTarget);
        }
    }
}
