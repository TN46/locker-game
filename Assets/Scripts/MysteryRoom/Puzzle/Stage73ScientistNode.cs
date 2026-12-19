using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum ScientistRole { BlackboardEquations, ExperimentBeaker }

    public class Stage73ScientistNode : InteractiveObject
    {
        [SerializeField] private Stage73ScientistController controller;
        [SerializeField] private ScientistRole role;

        public override string ActionLabel => role == ScientistRole.BlackboardEquations
            ? "Solve Blackboard Equations"
            : "Mix Reagent in Experiment Chamber";

        public void ConfigureSciNode(Stage73ScientistController ctrl, ScientistRole r, string title, string desc)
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
            if (role == ScientistRole.BlackboardEquations) controller.OpenEquationModal();
            else controller.PourSelectedBottle();
        }
    }
}
