using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum DoubleVaultRole { CalculatorPanel, BallMazePad }

    public class Stage80DoubleVaultNode : InteractiveObject
    {
        [SerializeField] private Stage80DoubleVaultController controller;
        [SerializeField] private DoubleVaultRole role;

        public override string ActionLabel => role == DoubleVaultRole.CalculatorPanel
            ? "Open Clock/Calendar Calculator"
            : "Tilt 3D Metal Ball Maze";

        public void ConfigureDoubleNode(Stage80DoubleVaultController ctrl, DoubleVaultRole r, string title, string desc)
        {
            controller = ctrl;
            role = r;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == DoubleVaultRole.CalculatorPanel) controller.OpenCalcModal();
            else controller.MoveBall(1, 0);
        }
    }
}
