using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum HeistRole { LaserMirror, GalleryPainting }

    public class Stage78MuseumHeistNode : InteractiveObject
    {
        [SerializeField] private Stage78MuseumHeistController controller;
        [SerializeField] private HeistRole role;
        [SerializeField] private int itemIdx;

        public override string ActionLabel => role == HeistRole.LaserMirror
            ? $"Rotate Mirror #{itemIdx + 1} (+45°)"
            : $"Inspect & Test {objectName}";

        public void ConfigureHeistNode(Stage78MuseumHeistController ctrl, HeistRole r, int idx, string title, string desc)
        {
            controller = ctrl;
            role = r;
            itemIdx = idx;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == HeistRole.LaserMirror) controller.RotateMirror(itemIdx);
            else controller.InspectPainting(itemIdx);
        }
    }
}
