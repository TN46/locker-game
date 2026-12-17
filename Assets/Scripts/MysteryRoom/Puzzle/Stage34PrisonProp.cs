using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage34PrisonProp : InteractiveObject
    {
        [SerializeField] private Stage34PrisonController controller;
        [SerializeField] private PrisonObjectType propType;

        public PrisonObjectType PropType => propType;
        public override string ActionLabel => propType == PrisonObjectType.Spoon
            ? "Collect Metal Spoon"
            : (propType == PrisonObjectType.LooseWallPanel ? "Pry Loose Wall Panel" : "Toggle Hide Spot");

        public void ConfigureProp(Stage34PrisonController ctrl, PrisonObjectType typeName, string dispName)
        {
            controller = ctrl;
            propType = typeName;
            objectName = dispName;
            canInspect = false;
            maxInteractDistance = 3.5f;
        }

        public override void Interact(InteractionManager manager)
        {
            controller?.InteractPrisonObject(this);
        }
    }
}
