using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage27HidingSpot : InteractiveObject
    {
        [SerializeField] private Stage27ShadowManController controller;
        public override string ActionLabel => controller != null && controller.IsPlayerHidden ? "Leave Hiding Spot" : "Hide Inside";

        public void ConfigureHidingSpot(Stage27ShadowManController ctrl, string spotName)
        {
            controller = ctrl;
            objectName = spotName;
            canInspect = false;
            maxInteractDistance = 3.4f;
        }

        public override void Interact(InteractionManager manager)
        {
            controller?.ToggleHideInSpot(this);
        }
    }
}
