using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Interactive ceiling fan controller for Stage 3. Rotates blades smoothly and toggles speed on inspect/interact.
    /// </summary>
    public class CeilingFanSpinner : InteractiveObject
    {
        [SerializeField] private Transform bladesTransform;
        [SerializeField] private float rotationSpeed = 42f;
        private bool isPaused;

        public override string ActionLabel => isPaused ? "Start Fan & Inspect" : "Pause Fan / Inspect";

        public void ConfigureFan(Transform blades, float speed = 42f)
        {
            bladesTransform = blades;
            rotationSpeed = speed;
            objectName = "Ceiling Fan";
            actionLabel = "Inspect Ceiling Fan";
            inspectDescription = "An ornate brass ceiling fan spinning gently overhead. Something metallic gleams near the fan housing!";
            canInspect = true;
            maxInteractDistance = 4.2f;
            inspectOffset = new Vector3(0f, -0.55f, 1.05f);
        }

        private void Update()
        {
            if (isPaused || bladesTransform == null) return;
            bladesTransform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.Self);
        }

        public override void Interact(InteractionManager manager)
        {
            isPaused = !isPaused;
            base.Interact(manager);
        }
    }
}
