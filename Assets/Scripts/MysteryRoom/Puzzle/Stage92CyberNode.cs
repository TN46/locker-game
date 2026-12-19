using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum CyberRole { PasswordTerminal, CircuitBoard, SecurityCamera }

    public class Stage92CyberNode : InteractiveObject
    {
        [SerializeField] private Stage92CyberController controller;
        [SerializeField] private CyberRole role;
        [SerializeField] private int paramIdx;

        public override string ActionLabel => role switch
        {
            CyberRole.PasswordTerminal => "Enter Server Password (4815)",
            CyberRole.CircuitBoard => $"Toggle Cyber Node #{paramIdx + 1}",
            _ => $"Scan CCTV Feed #{paramIdx + 1}"
        };

        public void ConfigureCyberNode(Stage92CyberController ctrl, CyberRole r, int idx, string title, string desc)
        {
            controller = ctrl; role = r; paramIdx = idx; objectName = title; inspectDescription = desc; canInspect = true; maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == CyberRole.PasswordTerminal) controller.SubmitTerminalPassword("4815");
            else if (role == CyberRole.CircuitBoard) controller.ToggleCircuitNode(paramIdx);
            else controller.ScanCameraFeed(paramIdx);
        }
    }
}
