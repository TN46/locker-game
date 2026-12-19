using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum PharaohRole { SandMound, Hieroglyph, StoneBlock }

    public class Stage94PharaohNode : InteractiveObject
    {
        [SerializeField] private Stage94PharaohController controller;
        [SerializeField] private PharaohRole role;
        [SerializeField] private int paramIdx;

        public override string ActionLabel => role switch
        {
            PharaohRole.SandMound => $"Sweep Pharaoh Sand Pile #{paramIdx + 1}",
            PharaohRole.Hieroglyph => $"Tap Hieroglyph: {objectName}",
            _ => $"Slide Tomb Block #{paramIdx + 1}"
        };

        public void ConfigurePharaohNode(Stage94PharaohController ctrl, PharaohRole r, int idx, string title, string desc)
        {
            controller = ctrl; role = r; paramIdx = idx; objectName = title; inspectDescription = desc; canInspect = true; maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == PharaohRole.SandMound) controller.BrushSand(paramIdx);
            else if (role == PharaohRole.Hieroglyph) controller.TapHieroglyph(paramIdx);
            else controller.SlideBlock(paramIdx);
        }
    }
}
