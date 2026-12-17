using TMPro;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage22BombWireButton : InteractiveObject
    {
        [SerializeField] private Stage22TimeBombController controller;
        [SerializeField] private string wireColor = "Blue";
        [SerializeField] private TextMeshPro worldLabel;
        private bool isAlreadyCut;

        public string WireColor => wireColor;
        public bool IsAlreadyCut => isAlreadyCut;

        public override string ActionLabel => controller != null && controller.IsDefused
            ? "Bomb Defused"
            : (isAlreadyCut ? $"{wireColor} Wire (Already Cut)" : $"Cut {wireColor} Wire");

        public void ConfigureWire(Stage22TimeBombController ctrl, string col, TextMeshPro label = null)
        {
            controller = ctrl;
            wireColor = col;
            worldLabel = label;
            isAlreadyCut = false;
            objectName = $"{col} Bomb Wire";
            canInspect = false;
            maxInteractDistance = 3.8f;
        }

        public void MarkCutVisual()
        {
            isAlreadyCut = true;
            if (worldLabel != null)
            {
                worldLabel.text = $"{wireColor.ToUpperInvariant()}\n(CUT)";
                worldLabel.color = Palette.EmeraldSuccess;
            }
            transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y * 0.45f, transform.localScale.z);
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (controller.CutWire(wireColor, out _) && !isAlreadyCut && controller.IsWireCut(wireColor))
            {
                MarkCutVisual();
            }
        }
    }
}
