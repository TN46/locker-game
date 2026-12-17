using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage30SymbolRelic : InteractiveObject
    {
        [SerializeField] private Stage30GuardianController controller;
        [SerializeField] private int symbolIndex; // 0..3
        [SerializeField] private string symbolName = "Fire";
        [SerializeField] private bool isStatueRune; // true when placed on statue
        [SerializeField] private Renderer runeRenderer;

        public int SymbolIndex => symbolIndex;
        public string SymbolName => symbolName;
        public bool IsStatueRune => isStatueRune;

        public override string ActionLabel => isStatueRune
            ? (controller != null && !controller.AllRelicsPlaced ? "Socket Collected Symbols" : $"Activate {symbolName} Rune")
            : $"Collect {symbolName} Relic";

        public void ConfigureSymbol(Stage30GuardianController ctrl, int idx, string nameStr, bool onStatue, Renderer rend)
        {
            controller = ctrl;
            symbolIndex = idx;
            symbolName = nameStr;
            isStatueRune = onStatue;
            runeRenderer = rend;
            objectName = onStatue ? $"Guardian {nameStr} Socket" : $"{nameStr} Symbol Relic";
            canInspect = false;
            maxInteractDistance = 3.5f;
        }

        public void SetGlow(Color c)
        {
            if (runeRenderer == null) return;
            Material m = Application.isPlaying ? runeRenderer.material : runeRenderer.sharedMaterial;
            m.color = c;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (!isStatueRune)
            {
                controller.CollectRelic(this);
            }
            else
            {
                controller.InteractStatueRune(symbolIndex);
            }
        }
    }
}
