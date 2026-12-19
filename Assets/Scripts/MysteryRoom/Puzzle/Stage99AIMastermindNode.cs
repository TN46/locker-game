using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum AiMasterRole { NumberMemory, HoloTarget, DigitalCircuit, AiTerminal }

    public class Stage99AIMastermindNode : InteractiveObject
    {
        [SerializeField] private Stage99AIMastermindController controller;
        [SerializeField] private AiMasterRole role;
        [SerializeField] private int paramIdx;

        public override string ActionLabel => role switch
        {
            AiMasterRole.NumberMemory => $"Enter AI Digit #{paramIdx}",
            AiMasterRole.HoloTarget => $"Shoot Holo Target #{paramIdx + 1}",
            AiMasterRole.DigitalCircuit => $"Toggle AI Grid Node #{paramIdx + 1}",
            _ => $"Access AI Clue Terminal #{paramIdx + 1}"
        };

        public void ConfigureAiNode(Stage99AIMastermindController ctrl, AiMasterRole r, int idx, string title, string desc)
        {
            controller = ctrl; role = r; paramIdx = idx; objectName = title; inspectDescription = desc; canInspect = true; maxInteractDistance = 5.5f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == AiMasterRole.NumberMemory) controller.EnterMemoryDigit(paramIdx);
            else if (role == AiMasterRole.HoloTarget) controller.ShootHoloTarget(paramIdx);
            else if (role == AiMasterRole.DigitalCircuit) controller.ToggleCircuitNode(paramIdx);
            else controller.AccessTerminal(paramIdx);
        }
    }
}
