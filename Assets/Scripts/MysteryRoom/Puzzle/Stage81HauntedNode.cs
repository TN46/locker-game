using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum HauntedRole { Candle, HauntedDoor, GhostSwitch }

    public class Stage81HauntedNode : InteractiveObject
    {
        [SerializeField] private Stage81HauntedController controller;
        [SerializeField] private HauntedRole role;
        [SerializeField] private int paramVal;

        public override string ActionLabel => role switch
        {
            HauntedRole.Candle => $"Extinguish Candle #{paramVal + 1}",
            HauntedRole.HauntedDoor => $"Open Haunted Door #{paramVal}",
            _ => "Pull Ghost Timing Switch"
        };

        public void ConfigureHauntedNode(Stage81HauntedController ctrl, HauntedRole r, int val, string title, string desc)
        {
            controller = ctrl;
            role = r;
            paramVal = val;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 4.0f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == HauntedRole.Candle) controller.ExtinguishCandle(paramVal);
            else if (role == HauntedRole.HauntedDoor) controller.OpenHauntedDoor(paramVal);
            else controller.TriggerGhostSwitch();
        }
    }
}
