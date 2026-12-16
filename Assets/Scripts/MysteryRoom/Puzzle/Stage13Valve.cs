using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage13Valve : InteractiveObject
    {
        [SerializeField] private Stage13PipePuzzleController controller;
        [SerializeField] private int valveIndex = 1;
        [SerializeField] private bool isOpen;

        public int ValveIndex => valveIndex;
        public bool IsOpen => isOpen;
        public override string ActionLabel => $"Turn Valve {valveIndex} ({(isOpen ? "OPEN" : "CLOSED")})";

        public void ConfigureValve(Stage13PipePuzzleController ctrl, int index, bool startOpen = false)
        {
            controller = ctrl; valveIndex = index; isOpen = startOpen;
            objectName = $"Water Valve {index}"; canInspect = false; maxInteractDistance = 3.8f;
            transform.localRotation = Quaternion.Euler(0f, 0f, isOpen ? 0f : 90f);
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller != null && (controller.IsFlowing || controller.IsTankFull))
            { UIManager.Instance?.ShowToast("Water flow has already activated!", false); return; }
            SetOpen(!isOpen);
        }

        public void SetOpen(bool open)
        {
            isOpen = open;
            transform.localRotation = Quaternion.Euler(0f, 0f, isOpen ? 0f : 90f);
            AudioManager.Instance?.PlaySfx(SfxType.WireConnect);
            UIManager.Instance?.ShowToast($"Valve {valveIndex}: {(isOpen ? "OPEN" : "CLOSED")}", false, 1.8f);
            UIManager.Instance?.UpdateInteractionPrompt(InteractionManager.Instance?.CurrentTarget);
            controller?.EvaluatePipeNetwork();
        }
    }
}
