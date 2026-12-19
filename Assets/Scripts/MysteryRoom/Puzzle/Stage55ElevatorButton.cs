using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage55ElevatorButton : InteractiveObject
    {
        [SerializeField] private Stage55ElevatorController controller;
        [SerializeField] private int floorNumber;

        public override string ActionLabel => floorNumber == -9 ? "Ride to Secret Floor B9" : $"Select Floor {floorNumber}";

        public void ConfigureFloorButton(Stage55ElevatorController ctrl, int floor, string title, string desc)
        {
            controller = ctrl;
            floorNumber = floor;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.5f;
        }

        public override void Interact(InteractionManager manager)
        {
            controller?.SelectFloor(floorNumber);
        }
    }
}
