using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage68CollectorNode : InteractiveObject
    {
        [SerializeField] private Stage68CollectorController controller;
        [SerializeField] private int alcoveIdx; // 0..3 Alcove puzzle switches, 4 = Central Artifact Pedestal

        public override string ActionLabel => alcoveIdx < 4
            ? $"Solve Alcove #{alcoveIdx + 1} Shrine"
            : "Place All 4 Relics on Central Pedestal";

        public void ConfigureAlcove(Stage68CollectorController ctrl, int idx, string title, string desc)
        {
            controller = ctrl;
            alcoveIdx = idx;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (alcoveIdx < 4) controller.ActivateAlcove(alcoveIdx);
            else controller.PlaceRelicsOnPedestal();
        }
    }
}
