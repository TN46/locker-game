using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage32LaserSwitch : InteractiveObject
    {
        [SerializeField] private Stage32LaserCorridorController controller;
        [SerializeField] private int switchIndex; // 0 or 1
        [SerializeField] private Renderer ledRenderer;

        public int SwitchIndex => switchIndex;
        public override string ActionLabel => $"Toggle Security Switch #{switchIndex + 1}";

        public void ConfigureLaserSwitch(Stage32LaserCorridorController ctrl, int idx, Renderer led)
        {
            controller = ctrl;
            switchIndex = idx;
            ledRenderer = led;
            objectName = $"Security Terminal #{idx + 1}";
            canInspect = false;
            maxInteractDistance = 3.5f;
        }

        public void SetLedColor(Color c)
        {
            if (ledRenderer == null) return;
            Material m = Application.isPlaying ? ledRenderer.material : ledRenderer.sharedMaterial;
            m.color = c;
        }

        public override void Interact(InteractionManager manager)
        {
            controller?.ToggleSecuritySwitch(switchIndex);
        }
    }
}
