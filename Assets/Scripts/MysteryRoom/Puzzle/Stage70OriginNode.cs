using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage70OriginNode : InteractiveObject
    {
        [SerializeField] private Stage70OriginBossController controller;
        [SerializeField] private int chamberIdx; // 0..3 = Ancient Chamber Trials, 4 = Central Origin Pedestal

        public override string ActionLabel => chamberIdx < 4
            ? $"Conquer Ancient Chamber #{chamberIdx + 1}"
            : "Unite 4 Relics at Origin Pedestal";

        public void ConfigureOriginNode(Stage70OriginBossController ctrl, int idx, string title, string desc)
        {
            controller = ctrl;
            chamberIdx = idx;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 4.0f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (chamberIdx < 4) controller.ConquerChamber(chamberIdx);
            else controller.UniteOriginPedestal();
        }
    }
}
