using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum TempleTrapRole { FloorTile, RotatingStatue }

    public class Stage74TempleTrapNode : InteractiveObject
    {
        [SerializeField] private Stage74TempleTrapController controller;
        [SerializeField] private TempleTrapRole role;
        [SerializeField] private int tileIndex;
        [SerializeField] private Renderer tileRenderer;

        public int TileIndex => tileIndex;
        public override string ActionLabel => role == TempleTrapRole.FloorTile
            ? $"Step on Tile #{tileIndex + 1}"
            : "Rotate Ancient Stone Statue (+90°)";

        public void ConfigureTempleNode(Stage74TempleTrapController ctrl, TempleTrapRole r, int idx, string title, string desc, Renderer rend = null)
        {
            controller = ctrl;
            role = r;
            tileIndex = idx;
            tileRenderer = rend;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.8f;
        }

        public void SetTileGlow(Color c)
        {
            if (tileRenderer == null) return;
            Material m = Application.isPlaying ? tileRenderer.material : tileRenderer.sharedMaterial;
            m.color = c;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == TempleTrapRole.FloorTile) controller.StepOnTile(tileIndex, this);
            else controller.RotateStatue();
        }
    }
}
