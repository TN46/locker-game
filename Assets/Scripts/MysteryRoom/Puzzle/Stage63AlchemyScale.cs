using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage63AlchemyScale : InteractiveObject
    {
        [SerializeField] private Stage63AlchemyController controller;
        [SerializeField] private int scaleIdx; // 0=A, 1=B, 2=C

        public override string ActionLabel => $"Adjust Scale #{scaleIdx + 1} Weight";

        public void ConfigureScale(Stage63AlchemyController ctrl, int idx, string title, string desc)
        {
            controller = ctrl;
            scaleIdx = idx;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.6f;
        }

        public override void Interact(InteractionManager manager)
        {
            controller?.CycleScaleWeight(scaleIdx);
        }
    }
}
