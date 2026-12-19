using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum CloneRole { ShadowMove, CloneSwitch, SyncPod, LabStorage }

    public class Stage95CloneNode : InteractiveObject
    {
        [SerializeField] private Stage95CloneController controller;
        [SerializeField] private CloneRole role;
        [SerializeField] private int paramIdx;

        public override string ActionLabel => role switch
        {
            CloneRole.ShadowMove => $"Copy Shadow Move #{paramIdx + 1}",
            CloneRole.CloneSwitch => $"Trigger Clone Breaker #{paramIdx + 1}",
            CloneRole.SyncPod => $"Advance Sync Pod #{paramIdx + 1}",
            _ => $"Search Cryo Container #{paramIdx + 1}"
        };

        public void ConfigureCloneNode(Stage95CloneController ctrl, CloneRole r, int idx, string title, string desc)
        {
            controller = ctrl; role = r; paramIdx = idx; objectName = title; inspectDescription = desc; canInspect = true; maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == CloneRole.ShadowMove) controller.CopyShadowMove(paramIdx);
            else if (role == CloneRole.CloneSwitch) controller.ToggleCloneSwitch(paramIdx);
            else if (role == CloneRole.SyncPod) controller.StepSyncPod(paramIdx);
            else controller.SearchStoragePod(paramIdx);
        }
    }
}
