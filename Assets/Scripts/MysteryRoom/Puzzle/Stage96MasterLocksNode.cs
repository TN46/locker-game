using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum MasterLockRole { MathScreen, TargetUnit, StorageCabinet, ClueStation }

    public class Stage96MasterLocksNode : InteractiveObject
    {
        [SerializeField] private Stage96MasterLocksController controller;
        [SerializeField] private MasterLockRole role;
        [SerializeField] private int paramIdx;

        public override string ActionLabel => role switch
        {
            MasterLockRole.MathScreen => "Solve Math Equation Screen (52)",
            MasterLockRole.TargetUnit => $"Shoot Target #{paramIdx}",
            MasterLockRole.StorageCabinet => $"Search Storage #{paramIdx + 1}",
            _ => $"Inspect Connected Clue #{paramIdx + 1}"
        };

        public void ConfigureMasterNode(Stage96MasterLocksController ctrl, MasterLockRole r, int idx, string title, string desc)
        {
            controller = ctrl; role = r; paramIdx = idx; objectName = title; inspectDescription = desc; canInspect = true; maxInteractDistance = 5.5f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == MasterLockRole.MathScreen) controller.SolveMath(52);
            else if (role == MasterLockRole.TargetUnit) controller.ShootTarget(paramIdx);
            else if (role == MasterLockRole.StorageCabinet) controller.SearchCabinet(paramIdx);
            else controller.InspectChainClue(paramIdx);
        }
    }
}
