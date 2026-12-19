using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum VaultLockRole { TumblerDial, BreakerSwitch }

    public class Stage50VaultLockNode : InteractiveObject
    {
        [SerializeField] private Stage50BankVaultController controller;
        [SerializeField] private VaultLockRole role;
        [SerializeField] private int switchIndex; // 0..2 for breakers

        public override string ActionLabel => role == VaultLockRole.TumblerDial
            ? "Turn Vault Tumbler Dial"
            : $"Toggle Breaker #{switchIndex + 1}";

        public void ConfigureVaultNode(Stage50BankVaultController ctrl, VaultLockRole r, int swIdx, string title, string desc)
        {
            controller = ctrl;
            role = r;
            switchIndex = swIdx;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.5f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == VaultLockRole.TumblerDial) controller.StepTumbler();
            else controller.ToggleBreaker(switchIndex);
        }
    }
}
