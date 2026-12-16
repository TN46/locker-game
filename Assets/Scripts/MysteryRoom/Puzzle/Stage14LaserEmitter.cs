using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage14LaserEmitter : InteractiveObject
    {
        [SerializeField] private Stage14LaserController controller;

        public override string ActionLabel => controller != null && controller.IsLaserOn ? "Laser ON (Switch OFF)" : "Activate Laser";

        public void ConfigureEmitter(Stage14LaserController ctrl)
        {
            controller = ctrl; objectName = "Laser Source"; canInspect = false; maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            controller.SetLaserOn(!controller.IsLaserOn);
            UIManager.Instance?.UpdateInteractionPrompt(this);
        }
    }
}
