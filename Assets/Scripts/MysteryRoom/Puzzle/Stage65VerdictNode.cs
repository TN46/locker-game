using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage65VerdictNode : InteractiveObject
    {
        [SerializeField] private Stage65VerdictController controller;
        [SerializeField] private int nodeRole; // 0 = Cycle Suspect, 1 = Cycle Exhibit, 2 = Cycle Timestamp, 3 = Deliver Gavel

        public override string ActionLabel => nodeRole switch
        {
            0 => "Select Suspect Dossier",
            1 => "Select Key Exhibit",
            2 => "Select Contradiction Time",
            _ => "Strike Judge's Gavel (Verdict)"
        };

        public void ConfigureVerdictNode(Stage65VerdictController ctrl, int role, string title, string desc)
        {
            controller = ctrl;
            nodeRole = role;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (nodeRole == 0) controller.CycleSuspect();
            else if (nodeRole == 1) controller.CycleExhibit();
            else if (nodeRole == 2) controller.CycleTime();
            else controller.SubmitVerdict();
        }
    }
}
