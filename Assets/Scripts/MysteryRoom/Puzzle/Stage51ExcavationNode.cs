using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum ExcavationRole { SandMound, MapTable, VaultSpot }

    public class Stage51ExcavationNode : InteractiveObject
    {
        [SerializeField] private Stage51TempleSandController controller;
        [SerializeField] private ExcavationRole role;
        [SerializeField] private int nodeIdx;

        public override string ActionLabel => role switch
        {
            ExcavationRole.SandMound => $"Brush Sand Mound #{nodeIdx + 1}",
            ExcavationRole.MapTable => "Reconstruct Ancient Map",
            _ => $"Excavate Vault Marker #{nodeIdx + 1}"
        };

        public void ConfigureExcavation(Stage51TempleSandController ctrl, ExcavationRole r, int idx, string title, string desc)
        {
            controller = ctrl;
            role = r;
            nodeIdx = idx;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.6f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == ExcavationRole.SandMound) controller.BrushSandMound(nodeIdx);
            else if (role == ExcavationRole.MapTable) controller.ReconstructMap();
            else controller.ExcavateTargetSpot(nodeIdx);
        }
    }
}
