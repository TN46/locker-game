using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum SubmarineRole { PipeSegment, EmergencyConsole }

    public class Stage79SubmarineNode : InteractiveObject
    {
        [SerializeField] private Stage79SubmarineController controller;
        [SerializeField] private SubmarineRole role;
        [SerializeField] private int pipeIdx;

        public override string ActionLabel => role == SubmarineRole.PipeSegment
            ? $"Rotate Submarine Pipe #{pipeIdx + 1}"
            : "Open Oxygen & Depth Emergency Panel";

        public void ConfigureSubNode(Stage79SubmarineController ctrl, SubmarineRole r, int idx, string title, string desc)
        {
            controller = ctrl;
            role = r;
            pipeIdx = idx;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == SubmarineRole.PipeSegment) controller.RotatePipe(pipeIdx);
            else controller.OpenEmergencyPanel();
        }
    }
}
