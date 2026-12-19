using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum RailwayRole { SignalSwitch, TrainCarriage }

    public class Stage77RailwayNode : InteractiveObject
    {
        [SerializeField] private Stage77RailwayController controller;
        [SerializeField] private RailwayRole role;
        [SerializeField] private int paramValue;

        public override string ActionLabel => role == RailwayRole.SignalSwitch
            ? $"Toggle Signal Lever #{paramValue + 1}"
            : $"Inspect Carriage #{paramValue}";

        public void ConfigureRailNode(Stage77RailwayController ctrl, RailwayRole r, int val, string title, string desc)
        {
            controller = ctrl;
            role = r;
            paramValue = val;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == RailwayRole.SignalSwitch) controller.CycleSignal(paramValue);
            else controller.SelectTrainCar(paramValue);
        }
    }
}
