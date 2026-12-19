using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum FrozenNodeRole { HeaterControl, ChannelValve, IceBlock }

    public class Stage52FrozenNode : InteractiveObject
    {
        [SerializeField] private Stage52FrozenSecretController controller;
        [SerializeField] private FrozenNodeRole role;
        [SerializeField] private int blockIdx;

        public override string ActionLabel => role switch
        {
            FrozenNodeRole.HeaterControl => "Cycle Heater Output",
            FrozenNodeRole.ChannelValve => "Switch Meltwater Channel",
            _ => blockIdx == 1 ? "Melt Key Ice Block" : "Melt Decoy Ice Block"
        };

        public void ConfigureFrozenNode(Stage52FrozenSecretController ctrl, FrozenNodeRole r, int idx, string title, string desc)
        {
            controller = ctrl;
            role = r;
            blockIdx = idx;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.6f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == FrozenNodeRole.HeaterControl) controller.CycleHeater();
            else if (role == FrozenNodeRole.ChannelValve) controller.ToggleChannel();
            else controller.AttemptMeltBlock(blockIdx);
        }
    }
}
