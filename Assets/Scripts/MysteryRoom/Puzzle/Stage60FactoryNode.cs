using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum FactoryNodeRole { RouteConveyor, ShutdownMachine }

    public class Stage60FactoryNode : InteractiveObject
    {
        [SerializeField] private Stage60FactoryController controller;
        [SerializeField] private FactoryNodeRole role;
        [SerializeField] private int machineIdx; // 0=Press, 1=Turbine, 2=Core

        public override string ActionLabel => role == FactoryNodeRole.RouteConveyor
            ? "Route Crate to Pressure Plate"
            : $"Shutdown {objectName}";

        public void ConfigureFactoryNode(Stage60FactoryController ctrl, FactoryNodeRole r, int idx, string title, string desc)
        {
            controller = ctrl;
            role = r;
            machineIdx = idx;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.6f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == FactoryNodeRole.RouteConveyor) controller.CycleConveyorRoute();
            else controller.ShutdownMachine(machineIdx);
        }
    }
}
