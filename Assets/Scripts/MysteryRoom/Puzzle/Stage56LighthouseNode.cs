using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum LighthouseRole { InstallOptics, RotateBeam, LockSignal }

    public class Stage56LighthouseNode : InteractiveObject
    {
        [SerializeField] private Stage56LighthouseController controller;
        [SerializeField] private LighthouseRole role;

        public override string ActionLabel => role switch
        {
            LighthouseRole.InstallOptics => "Install Lens & Amber Filter",
            LighthouseRole.RotateBeam => "Rotate Lighthouse Beacon (+45°)",
            _ => "Send Coastal Marker Signal"
        };

        public void ConfigureLighthouseNode(Stage56LighthouseController ctrl, LighthouseRole r, string title, string desc)
        {
            controller = ctrl;
            role = r;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.6f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == LighthouseRole.InstallOptics) controller.InstallOptics();
            else if (role == LighthouseRole.RotateBeam) controller.StepAngle();
            else controller.LockCoastalSignal();
        }
    }
}
