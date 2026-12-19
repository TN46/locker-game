using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum CrazyCarnivalRole { BalloonStand, RingPole, PrizeWheel }

    public class Stage87CarnivalNode : InteractiveObject
    {
        [SerializeField] private Stage87CarnivalController controller;
        [SerializeField] private CrazyCarnivalRole role;
        [SerializeField] private int itemIdx;

        public override string ActionLabel => role switch
        {
            CrazyCarnivalRole.BalloonStand => $"Pop {objectName}",
            CrazyCarnivalRole.RingPole => $"Toss Ring onto {objectName}",
            _ => "Stop Spinning Carnival Prize Wheel"
        };

        public void ConfigureCarnivalNode(Stage87CarnivalController ctrl, CrazyCarnivalRole r, int idx, string title, string desc)
        {
            controller = ctrl;
            role = r;
            itemIdx = idx;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 5.5f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == CrazyCarnivalRole.BalloonStand) controller.ShootBalloon(itemIdx);
            else if (role == CrazyCarnivalRole.RingPole) controller.TossRingOnPole(itemIdx);
            else controller.StopPrizeWheel();
        }
    }
}
