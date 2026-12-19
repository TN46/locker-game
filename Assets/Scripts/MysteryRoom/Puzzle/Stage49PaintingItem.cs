using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage49PaintingItem : InteractiveObject
    {
        [SerializeField] private Stage49GalleryController controller;
        [SerializeField] private int paintingIdx;
        [SerializeField] private string loupeDetails;

        public int PaintingIndex => paintingIdx;
        public string LoupeDetails => loupeDetails;
        public override string ActionLabel => $"Magnify {objectName}";

        public void ConfigurePainting(Stage49GalleryController ctrl, int idx, string title, string details)
        {
            controller = ctrl;
            paintingIdx = idx;
            loupeDetails = details;
            objectName = title;
            inspectDescription = details;
            canInspect = true;
            maxInteractDistance = 3.6f;
        }

        public override void Interact(InteractionManager manager)
        {
            controller?.InspectPainting(this);
        }
    }
}
