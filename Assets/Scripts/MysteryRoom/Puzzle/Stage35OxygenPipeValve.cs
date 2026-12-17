using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage35OxygenPipeValve : InteractiveObject
    {
        [SerializeField] private Stage35UnderwaterController controller;
        [SerializeField] private int valveIndex; // 0=A, 1=B, 2=C, 3=D
        [SerializeField] private bool isO2RefillStation;
        [SerializeField] private string valveLabel = "A";

        public int ValveIndex => valveIndex;
        public bool IsO2RefillStation => isO2RefillStation;
        public override string ActionLabel => isO2RefillStation ? "Refill Oxygen Tank (100%)" : $"Turn Valve {valveLabel}";

        public void ConfigureUnderwaterObject(Stage35UnderwaterController ctrl, int idx, string lbl, bool o2Station)
        {
            controller = ctrl;
            valveIndex = idx;
            valveLabel = lbl;
            isO2RefillStation = o2Station;
            objectName = o2Station ? "Oxygen Supply Station" : $"Pressure Valve {lbl}";
            canInspect = false;
            maxInteractDistance = 3.5f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (isO2RefillStation) controller.RefillOxygen();
            else controller.TurnValve(this);
        }
    }
}
