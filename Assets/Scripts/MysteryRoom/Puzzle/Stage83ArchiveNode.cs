using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum ArchiveRole { AncientScroll, LockedBox1, BookshelfBook4, StoneStatue }

    public class Stage83ArchiveNode : InteractiveObject
    {
        [SerializeField] private Stage83ArchiveController controller;
        [SerializeField] private ArchiveRole role;

        public override string ActionLabel => role switch
        {
            ArchiveRole.AncientScroll => "Decode First Ancient Scroll",
            ArchiveRole.LockedBox1 => "Open First Archive Box (725)",
            ArchiveRole.BookshelfBook4 => "Pull Tome #4 on Stone Bookshelf",
            _ => "Align Rotating Statue Runes"
        };

        public void ConfigureArchiveNode(Stage83ArchiveController ctrl, ArchiveRole r, string title, string desc)
        {
            controller = ctrl;
            role = r;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == ArchiveRole.AncientScroll) controller.ReadScroll();
            else if (role == ArchiveRole.LockedBox1) controller.OpenFirstBox(725);
            else if (role == ArchiveRole.BookshelfBook4) controller.InspectBook4();
            else controller.CycleStatuePose();
        }
    }
}
