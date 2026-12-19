using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum UltimateRole { SecretFloorPanel, ChainNode, TargetOrMirror, CombinedMaster }

    public class Stage100UltimateNode : InteractiveObject
    {
        [SerializeField] private Stage100UltimateController controller;
        [SerializeField] private UltimateRole role;
        [SerializeField] private int paramIdx;

        public override string ActionLabel => role switch
        {
            UltimateRole.SecretFloorPanel => $"Search {objectName}",
            UltimateRole.ChainNode => $"Examine Connected Clue #{paramIdx + 1}",
            UltimateRole.TargetOrMirror => paramIdx < 2 ? $"Shoot Target #{paramIdx + 1}" : $"Rotate Laser Mirror #{paramIdx - 1}",
            _ => "Activate Combined Master Cipher (1947)"
        };

        public void ConfigureUltimateNode(Stage100UltimateController ctrl, UltimateRole r, int idx, string title, string desc)
        {
            controller = ctrl; role = r; paramIdx = idx; objectName = title; inspectDescription = desc; canInspect = true; maxInteractDistance = 5.5f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == UltimateRole.SecretFloorPanel) controller.SearchSecretObject(paramIdx);
            else if (role == UltimateRole.ChainNode) controller.InspectChainClue(paramIdx);
            else if (role == UltimateRole.TargetOrMirror)
            {
                if (paramIdx < 2) controller.ShootFinalTarget(paramIdx);
                else controller.RotateFinalMirror(paramIdx - 2);
            }
            else controller.SolveCombinedPuzzle("1947");
        }
    }
}
