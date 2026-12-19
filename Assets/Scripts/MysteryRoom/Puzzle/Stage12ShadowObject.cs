using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage12ShadowObject : InteractiveObject
    {
        [SerializeField] private Stage12ShadowController controller;
        [SerializeField] private string itemLabel = "Wooden Chair";
        [SerializeField] private int currentSlotIndex = 0;
        [SerializeField] private int targetSlotIndex = 0;
        [SerializeField] private int currentRotSteps = 1;
        [SerializeField] private int targetRotSteps = 0;
        [SerializeField] private Vector3[] slotWorldPositions;
        [SerializeField] private Transform liveCastShadow;

        public string ItemLabel => itemLabel;
        public int CurrentSlotIndex => currentSlotIndex;
        public int TargetSlotIndex => targetSlotIndex;
        public int CurrentRotSteps => currentRotSteps;
        public Transform LiveCastShadow => liveCastShadow;
        // Exact 4-step orientation check (0/90/180/270 deg) so backwards (180 deg) does NOT count as aligned.
        public bool IsAligned => currentSlotIndex == targetSlotIndex && (currentRotSteps % 4) == (targetRotSteps % 4);

        public override string ActionLabel => controller != null && controller.IsSolved ? $"{itemLabel} (Aligned)" : $"Adjust {itemLabel}";

        public void ConfigureShadowObject(Stage12ShadowController ctrl, string label, int startSlot, int goalSlot, int startRot, int goalRot, Vector3[] positions, Transform castShadow = null)
        {
            controller = ctrl; itemLabel = label; objectName = label;
            currentSlotIndex = startSlot; targetSlotIndex = goalSlot;
            currentRotSteps = startRot % 4; targetRotSteps = goalRot % 4;
            slotWorldPositions = positions;
            liveCastShadow = castShadow;
            canInspect = false; maxInteractDistance = 3.8f;
            ApplyPose();
        }

        public void AssignSlotSilent(int slot)
        {
            if (slotWorldPositions == null || slot < 0 || slot >= slotWorldPositions.Length) return;
            currentSlotIndex = slot;
            ApplyPose();
        }

        public void SetSlot(int slot)
        {
            if (slotWorldPositions == null || slot < 0 || slot >= slotWorldPositions.Length) return;
            if (controller != null)
            {
                controller.MoveObjectToSlotWithSwap(this, slot);
                return;
            }
            currentSlotIndex = slot;
            ApplyPose();
        }

        public void RotateStep(int delta = 1)
        {
            currentRotSteps = (currentRotSteps + delta + 4) % 4;
            ApplyPose();
            controller?.EvaluateAlignment();
        }

        private void ApplyPose()
        {
            if (slotWorldPositions != null && currentSlotIndex >= 0 && currentSlotIndex < slotWorldPositions.Length)
                transform.position = slotWorldPositions[currentSlotIndex];
            transform.rotation = Quaternion.Euler(0f, currentRotSteps * 90f, 0f);
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller != null && controller.IsSolved) { UIManager.Instance?.ShowToast("Shadows aligned! Wall code is 4826.", false); return; }
            controller?.OpenObjectAdjustModal(this);
        }
    }
}
