using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum ToyNodeRole { AssembleBench, ToggleDirection, ToggleSpeed }

    public class Stage48ToyPartNode : InteractiveObject
    {
        [SerializeField] private Stage48ToyFactoryController controller;
        [SerializeField] private ToyNodeRole role;

        public override string ActionLabel => role switch
        {
            ToyNodeRole.AssembleBench => "Assemble Toy on Workbench",
            ToyNodeRole.ToggleDirection => "Flip Conveyor Direction",
            _ => "Toggle Conveyor Speed"
        };

        public void ConfigureToyNode(Stage48ToyFactoryController ctrl, ToyNodeRole r, string title, string desc)
        {
            controller = ctrl;
            role = r;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.5f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == ToyNodeRole.AssembleBench) controller.TryAssembleToy();
            else if (role == ToyNodeRole.ToggleDirection) controller.ToggleDirection();
            else controller.ToggleSpeed();
        }
    }
}
