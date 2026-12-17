using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage27PowerSwitch : InteractiveObject
    {
        [SerializeField] private Stage27ShadowManController controller;
        [SerializeField] private int switchIndex;
        [SerializeField] private Renderer indicatorRenderer;
        private bool isActivated;

        public bool IsActivated => isActivated;
        public int SwitchIndex => switchIndex;
        public override string ActionLabel => isActivated ? $"Breaker #{switchIndex + 1} (ON)" : $"Flip Breaker #{switchIndex + 1}";

        public void ConfigureSwitch(Stage27ShadowManController ctrl, int idx, Renderer ind)
        {
            controller = ctrl;
            switchIndex = idx;
            indicatorRenderer = ind;
            objectName = $"Emergency Switch #{idx + 1}";
            canInspect = false;
            maxInteractDistance = 3.2f;
            SetIndicator(Palette.DangerRed);
        }

        public void ActivateSwitch()
        {
            if (isActivated) return;
            isActivated = true;
            SetIndicator(Palette.EmeraldSuccess);
            controller?.OnSwitchActivated(this);
        }

        private void SetIndicator(Color c)
        {
            if (indicatorRenderer == null) return;
            Material m = Application.isPlaying ? indicatorRenderer.material : indicatorRenderer.sharedMaterial;
            m.color = c;
        }

        public override void Interact(InteractionManager manager)
        {
            ActivateSwitch();
        }
    }
}
