using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum CathedralRole { SunAngleDial, FloorPrism }

    public class Stage67CathedralNode : InteractiveObject
    {
        [SerializeField] private Stage67CathedralController controller;
        [SerializeField] private CathedralRole role;
        [SerializeField] private int prismIdx;

        public override string ActionLabel => role == CathedralRole.SunAngleDial
            ? "Adjust Cathedral Sun Mirror Angle"
            : $"Cycle Floor Prism #{prismIdx + 1}";

        public void ConfigureCathedralNode(Stage67CathedralController ctrl, CathedralRole r, int idx, string title, string desc)
        {
            controller = ctrl;
            role = r;
            prismIdx = idx;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == CathedralRole.SunAngleDial) controller.CycleSunAngle();
            else controller.CyclePrism(prismIdx);
        }
    }
}
