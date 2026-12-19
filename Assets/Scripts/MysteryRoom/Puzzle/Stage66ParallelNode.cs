using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum ParallelRole { ToggleReality, PushStoneBlock, OpenRealityBChest }

    public class Stage66ParallelNode : InteractiveObject
    {
        [SerializeField] private Stage66ParallelRoomController controller;
        [SerializeField] private ParallelRole role;

        public override string ActionLabel => role switch
        {
            ParallelRole.ToggleReality => "Shift Reality (A <-> B)",
            ParallelRole.PushStoneBlock => "Move Heavy Stone Block",
            _ => "Unlock Parallel Chest"
        };

        public void ConfigureParallelNode(Stage66ParallelRoomController ctrl, ParallelRole r, string title, string desc)
        {
            controller = ctrl;
            role = r;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == ParallelRole.ToggleReality) controller.ToggleReality();
            else if (role == ParallelRole.PushStoneBlock) controller.MoveRealityABlock();
            else controller.OpenRealityBChest();
        }
    }
}
