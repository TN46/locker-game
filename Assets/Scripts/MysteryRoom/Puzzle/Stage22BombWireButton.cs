using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage22BombWireButton : InteractiveObject
    {
        [SerializeField] private Stage22TimeBombController controller;
        [SerializeField] private string wireColor = "Blue";

        public string WireColor => wireColor;
        public override string ActionLabel => controller != null && controller.IsDefused ? "Bomb Defused" : $"Cut {wireColor} Wire";

        public void ConfigureWire(Stage22TimeBombController ctrl, string col)
        {
            controller = ctrl; wireColor = col;
            objectName = $"{col} Bomb Wire"; canInspect = false; maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            controller?.CutWire(wireColor, out _);
        }
    }
}
