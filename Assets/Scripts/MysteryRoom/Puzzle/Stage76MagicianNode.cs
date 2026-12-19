using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum MagicianRole { CardTable, MagicBox }

    public class Stage76MagicianNode : InteractiveObject
    {
        [SerializeField] private Stage76MagicianController controller;
        [SerializeField] private MagicianRole role;
        [SerializeField] private int boxIndex;

        public override string ActionLabel => role == MagicianRole.CardTable
            ? "Play 5-Card Memory Trick"
            : $"Choose Magic Box #{boxIndex + 1}";

        public void ConfigureMagicNode(Stage76MagicianController ctrl, MagicianRole r, int idx, string title, string desc)
        {
            controller = ctrl;
            role = r;
            boxIndex = idx;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == MagicianRole.CardTable) controller.OpenCardTrick();
            else controller.PickMagicBox(boxIndex);
        }
    }
}
