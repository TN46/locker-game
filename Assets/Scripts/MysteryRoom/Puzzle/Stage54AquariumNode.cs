using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum AquaRole { FishTankFeed, TankValve }

    public class Stage54AquariumNode : InteractiveObject
    {
        [SerializeField] private Stage54AquariumController controller;
        [SerializeField] private AquaRole role;
        [SerializeField] private int tankIdx;

        public override string ActionLabel => role == AquaRole.FishTankFeed
            ? $"Feed {objectName}"
            : $"Rotate Tank #{tankIdx + 1} Valve";

        public void ConfigureAquaNode(Stage54AquariumController ctrl, AquaRole r, int idx, string title, string desc)
        {
            controller = ctrl;
            role = r;
            tankIdx = idx;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.6f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == AquaRole.FishTankFeed) controller.FeedTank(tankIdx);
            else controller.CycleValve(tankIdx);
        }
    }
}
