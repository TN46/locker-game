using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum TailorNodeType { ThreadSpool, StitchSlot }

    public class Stage46TailorNode : InteractiveObject
    {
        [SerializeField] private Stage46TailorController controller;
        [SerializeField] private TailorNodeType nodeType;
        [SerializeField] private int indexValue; // Thread 0=Red,1=Gold,2=Blue or Slot 0..2
        [SerializeField] private string labelText;

        public override string ActionLabel => nodeType == TailorNodeType.ThreadSpool
            ? $"Select Thread: {labelText}"
            : $"Stitch Pattern Slot #{indexValue + 1}";

        public void ConfigureNode(Stage46TailorController ctrl, TailorNodeType type, int idx, string title, string desc)
        {
            controller = ctrl;
            nodeType = type;
            indexValue = idx;
            labelText = title;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.5f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (nodeType == TailorNodeType.ThreadSpool) controller.SelectThread(indexValue);
            else controller.CycleStitchSlot(indexValue);
        }
    }
}
