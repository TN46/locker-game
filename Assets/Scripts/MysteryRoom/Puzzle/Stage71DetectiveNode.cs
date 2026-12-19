using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum DetectiveNodeRole { MagnifyingGlass, DeskDrawer, BookshelfBook, InvestigationBoard }

    public class Stage71DetectiveNode : InteractiveObject
    {
        [SerializeField] private Stage71DetectiveController controller;
        [SerializeField] private DetectiveNodeRole role;
        [SerializeField] private int paramIndex;

        public override string ActionLabel => role switch
        {
            DetectiveNodeRole.MagnifyingGlass => "Inspect Photo with Magnifying Loupe",
            DetectiveNodeRole.DeskDrawer => "Search Locked Desk Drawer",
            DetectiveNodeRole.BookshelfBook => $"Inspect Case Book #{paramIndex}",
            _ => "Examine Investigation Board"
        };

        public void ConfigureNode(Stage71DetectiveController ctrl, DetectiveNodeRole r, int idx, string title, string desc)
        {
            controller = ctrl;
            role = r;
            paramIndex = idx;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == DetectiveNodeRole.MagnifyingGlass) controller.OpenPhotoLoupe();
            else if (role == DetectiveNodeRole.DeskDrawer) controller.OpenDeskDrawer();
            else if (role == DetectiveNodeRole.BookshelfBook) controller.InspectBook(paramIndex);
            else controller.CycleBoardSymbol(paramIndex);
        }
    }
}
