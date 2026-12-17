using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage21FloorTrapTile : InteractiveObject
    {
        [SerializeField] private Stage21FloorTrapController controller;
        [SerializeField] private int tileIndex = 0; // 0..8 grid
        [SerializeField] private string symbolName = "Sun";
        [SerializeField] private Renderer highlightRenderer;

        public int TileIndex => tileIndex;
        public string SymbolName => symbolName;
        public override string ActionLabel => $"Step Tile #{tileIndex + 1} ({symbolName})";

        public void ConfigureTile(Stage21FloorTrapController ctrl, int idx, string symbol, Renderer rend)
        {
            controller = ctrl; tileIndex = idx; symbolName = symbol; highlightRenderer = rend;
            objectName = $"Floor Tile ({symbol})"; canInspect = false; maxInteractDistance = 4.2f;
        }

        public void SetStateColor(Color c)
        {
            if (highlightRenderer == null) return;
            Material m = Application.isPlaying ? highlightRenderer.material : highlightRenderer.sharedMaterial;
            m.color = c;
        }

        public override void Interact(InteractionManager manager)
        {
            controller?.StepOnTile(this);
        }
    }
}
