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
        [SerializeField] private bool isRunning = true;
        [SerializeField] private bool switchControlledOnly = false;

        private float currentSpeed;

        public bool IsRunning => isRunning;
        public override string ActionLabel => switchControlledOnly ? "Inspect Ceiling Fan" : (isRunning ? "Pause Fan / Inspect" : "Start Fan & Inspect");

        public void ConfigureFan(Transform blades, float speed = 42f, bool startRunning = true, bool wallSwitchOnly = false, string customDesc = null)
        {
            bladesTransform = blades;
            rotationSpeed = speed;
            isRunning = startRunning;
            switchControlledOnly = wallSwitchOnly;
            currentSpeed = startRunning ? speed : 0f;
            objectName = "Ceiling Fan";
            actionLabel = ActionLabel;
            inspectDescription = string.IsNullOrEmpty(customDesc)
                ? "An ornate brass ceiling fan spinning gently overhead. Something metallic gleams near the fan housing!"
                : customDesc;
            canInspect = true;
            maxInteractDistance = 4.2f;
            inspectOffset = new Vector3(0f, -0.55f, 1.05f);
        }

        public void TurnOn()
        {
            isRunning = true;
        }

        private void Update()
        {
            if (bladesTransform == null) return;
            float target = isRunning ? rotationSpeed : 0f;
            currentSpeed = Mathf.Lerp(currentSpeed, target, 1f - Mathf.Exp(-3.5f * Time.deltaTime));
            if (currentSpeed > 0.05f)
            {
                bladesTransform.Rotate(Vector3.up, currentSpeed * Time.deltaTime, Space.Self);
            }
        }

        public override void Interact(InteractionManager manager)
        {
            if (!switchControlledOnly)
            {
                isRunning = !isRunning;
            }
            base.Interact(manager);
        }
    }
}
