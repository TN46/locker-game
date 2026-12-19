using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum MechanicalRole { GearSocket, ConveyorSorter, TimedLever }

    public class Stage86MechanicalNode : InteractiveObject
    {
        [SerializeField] private Stage86MechanicalController controller;
        [SerializeField] private MechanicalRole role;
        [SerializeField] private int paramIdx;

        public override string ActionLabel => role switch
        {
            MechanicalRole.GearSocket => $"Install Missing Gear #{paramIdx + 1}",
            MechanicalRole.ConveyorSorter => $"Route Conveyor -> Bin #{paramIdx + 1}",
            _ => $"Pull Timed Lever #{paramIdx + 1}"
        };

        public void ConfigureMechNode(Stage86MechanicalController ctrl, MechanicalRole r, int idx, string title, string desc)
        {
            controller = ctrl;
            role = r;
            paramIdx = idx;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == MechanicalRole.GearSocket) controller.InstallGear(paramIdx);
            else if (role == MechanicalRole.ConveyorSorter) controller.SortConveyorItem(paramIdx);
            else controller.PullTimedLever(paramIdx);
        }
    }
}
