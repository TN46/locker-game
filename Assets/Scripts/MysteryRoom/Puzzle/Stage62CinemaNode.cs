using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage62CinemaNode : InteractiveObject
    {
        [SerializeField] private Stage62CinemaController controller;
        [SerializeField] private int reelSlotAction; // -1 = Play Projector, 0..3 = Load Reel Act I..IV

        public override string ActionLabel => reelSlotAction < 0
            ? "Load Reels & Run Film Projector"
            : $"Load Film Reel #{reelSlotAction + 1}";

        public void ConfigureCinemaNode(Stage62CinemaController ctrl, int actionIdx, string title, string desc)
        {
            controller = ctrl;
            reelSlotAction = actionIdx;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (reelSlotAction < 0) controller.TryProjectFilm();
            else controller.LoadNextReel(reelSlotAction);
        }
    }
}
