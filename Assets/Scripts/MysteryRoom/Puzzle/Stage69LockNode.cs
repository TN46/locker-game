using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum LocksmithRole { MechDial, SymbolWheel, SequencePin }

    public class Stage69LockNode : InteractiveObject
    {
        [SerializeField] private Stage69LocksmithController controller;
        [SerializeField] private LocksmithRole role;
        [SerializeField] private int paramValue;

        public override string ActionLabel => role switch
        {
            LocksmithRole.MechDial => "Step Mechanical Dial",
            LocksmithRole.SymbolWheel => "Cycle Celestial Symbol",
            _ => $"Press Sequence Pin #{paramValue}"
        };

        public void ConfigureLockNode(Stage69LocksmithController ctrl, LocksmithRole r, int p, string title, string desc)
        {
            controller = ctrl;
            role = r;
            paramValue = p;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == LocksmithRole.MechDial) controller.StepMechDial();
            else if (role == LocksmithRole.SymbolWheel) controller.PressSymbol(paramValue);
            else controller.PressSequencePin(paramValue);
        }
    }
}
