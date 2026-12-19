using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum PrisonRole { CctvMonitor, ClueDrawer, LaserGridStep }

    public class Stage90PrisonNode : InteractiveObject
    {
        [SerializeField] private Stage90PrisonController controller;
        [SerializeField] private PrisonRole role;
        [SerializeField] private int paramIdx;

        public override string ActionLabel => role switch
        {
            PrisonRole.CctvMonitor => $"Inspect CCTV Monitor #{paramIdx + 1}",
            PrisonRole.ClueDrawer => "Unlock 4-Clue Security Drawer (9042)",
            _ => "Bypass Moving Laser Corridor Step"
        };

        public void ConfigurePrisonNode(Stage90PrisonController ctrl, PrisonRole r, int idx, string title, string desc)
        {
            controller = ctrl;
            role = r;
            paramIdx = idx;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 4.0f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == PrisonRole.CctvMonitor) controller.InspectCamera(paramIdx);
            else if (role == PrisonRole.ClueDrawer) controller.UnlockSecurityDrawer("9042");
            else controller.AdvanceLaserCorridor(paramIdx);
        }
    }
}
