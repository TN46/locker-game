using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage43ClockGearNode : InteractiveObject
    {
        [SerializeField] private Stage43ClockworkController controller;
        [SerializeField] private int shaftIndex; // 0=Large, 1=Medium, 2=Small

        public int ShaftIndex => shaftIndex;
        public override string ActionLabel => controller != null
            ? controller.GetShaftActionLabel(shaftIndex)
            : $"Inspect Gear Shaft #{shaftIndex + 1}";

        public void ConfigureShaft(Stage43ClockworkController ctrl, int idx, string title)
        {
            controller = ctrl;
            shaftIndex = idx;
            objectName = title;
            canInspect = false;
            maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            controller?.InteractShaft(shaftIndex);
        }
    }
}
