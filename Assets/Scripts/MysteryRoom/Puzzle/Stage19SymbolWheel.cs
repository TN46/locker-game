using TMPro;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum TempleSymbol { Sun = 0, Moon = 1, Eye = 2, Star = 3, Triangle = 4 }

    public class Stage19SymbolWheel : InteractiveObject
    {
        [SerializeField] private Stage19TempleController controller;
        [SerializeField] private int wheelIndex = 1;
        [SerializeField] private TempleSymbol currentSymbol = TempleSymbol.Sun;
        [SerializeField] private TextMeshPro symbolWorldText;

        public int WheelIndex => wheelIndex;
        public TempleSymbol CurrentSymbol => currentSymbol;
        public override string ActionLabel => $"Rotate Wheel {wheelIndex} ({currentSymbol})";

        public void ConfigureWheel(Stage19TempleController ctrl, int index, TempleSymbol initial, TextMeshPro label)
        {
            controller = ctrl; wheelIndex = index; symbolWorldText = label;
            objectName = $"Stone Wheel {index}"; canInspect = false; maxInteractDistance = 3.8f;
            SetSymbol(initial);
        }

        public void SetSymbol(TempleSymbol sym)
        {
            currentSymbol = sym;
            transform.localRotation = Quaternion.Euler(0f, 0f, (int)sym * 72f);
            if (symbolWorldText != null)
            {
                symbolWorldText.text = sym.ToString().ToUpperInvariant();
                symbolWorldText.transform.localRotation = Quaternion.Euler(0f, 0f, -(int)sym * 72f);
            }
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller != null && controller.IsDoorOpened) { UIManager.Instance?.ShowToast("The ancient stone door is already open!", false); return; }
            TempleSymbol next = (TempleSymbol)(((int)currentSymbol + 1) % 5);
            SetSymbol(next);
            AudioManager.Instance?.PlaySfx(SfxType.StoneGrind);
            UIManager.Instance?.ShowToast($"Wheel {wheelIndex}: {next}", false, 1.6f);
            UIManager.Instance?.UpdateInteractionPrompt(this);
            controller?.EvaluateWheels();
        }
    }
}
