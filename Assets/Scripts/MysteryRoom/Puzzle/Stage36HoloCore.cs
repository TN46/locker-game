using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage36HoloCore : InteractiveObject
    {
        [SerializeField] private Stage36HologramController controller;
        [SerializeField] private int coreIndex; // 0, 1, 2
        [SerializeField] private int targetRotation = 90;
        [SerializeField] private int currentRotation = 0;
        [SerializeField] private Renderer coreRenderer;

        public int CoreIndex => coreIndex;
        public int TargetRotation => targetRotation;
        public int CurrentRotation => currentRotation;
        public bool IsAligned => currentRotation % 360 == targetRotation % 360;
        public override string ActionLabel => $"Align Holo Core #{coreIndex + 1} ({currentRotation}°)";

        public void ConfigureHoloCore(Stage36HologramController ctrl, int idx, int tgtRot, Renderer rend, int startRot = 0)
        {
            controller = ctrl;
            coreIndex = idx;
            targetRotation = tgtRot;
            coreRenderer = rend;
            currentRotation = startRot;
            objectName = $"Hologram Shard #{idx + 1}";
            canInspect = false;
            maxInteractDistance = 3.5f;
            RefreshColor();
        }

        public void RotateCoreStep()
        {
            currentRotation = (currentRotation + 90) % 360;
            transform.localRotation = Quaternion.Euler(0f, currentRotation, 0f);
            RefreshColor();
            controller?.OnCoreAdjusted(this);
        }

        public void SetRotationDirect(int rot)
        {
            currentRotation = ((rot % 360) + 360) % 360;
            transform.localRotation = Quaternion.Euler(0f, currentRotation, 0f);
            RefreshColor();
        }

        private void RefreshColor()
        {
            if (coreRenderer == null) return;
            Material m = Application.isPlaying ? coreRenderer.material : coreRenderer.sharedMaterial;
            m.color = IsAligned ? Palette.EmeraldSuccess : Palette.HoloCyan;
        }

        public override void Interact(InteractionManager manager)
        {
            RotateCoreStep();
        }
    }
}
