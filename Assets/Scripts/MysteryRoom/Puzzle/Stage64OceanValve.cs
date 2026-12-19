using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage64OceanValve : InteractiveObject
    {
        [SerializeField] private Stage64MechOceanController controller;
        [SerializeField] private int chamberIdx;

        public override string ActionLabel => $"Adjust Chamber {(char)('A' + chamberIdx)} Floodgate";

        public void ConfigureGate(Stage64MechOceanController ctrl, int idx, string title, string desc)
        {
            controller = ctrl;
            chamberIdx = idx;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.6f;
        }

        public override void Interact(InteractionManager manager)
        {
            controller?.CycleChamberLevel(chamberIdx);
        }
    }
}
