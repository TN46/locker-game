using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum MathLabRole { StepEquationBoard, SequenceTerminal, MechanicalScale }

    public class Stage85MathLabNode : InteractiveObject
    {
        [SerializeField] private Stage85MathLabController controller;
        [SerializeField] private MathLabRole role;

        public override string ActionLabel => role switch
        {
            MathLabRole.StepEquationBoard => "Solve 3-Step Math Whiteboard",
            MathLabRole.SequenceTerminal => "Enter Missing Sequence Number",
            _ => "Adjust Scale Weight Combo (18kg)"
        };

        public void ConfigureMathNode(Stage85MathLabController ctrl, MathLabRole r, string title, string desc)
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
            if (role == MathLabRole.StepEquationBoard) controller.OpenEqModal();
            else if (role == MathLabRole.SequenceTerminal) controller.OpenSeqModal();
            else controller.CycleScaleTotal();
        }
    }
}
