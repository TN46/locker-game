using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage61PortraitProp : InteractiveObject
    {
        [SerializeField] private Stage61PortraitsController controller;
        [SerializeField] private int portraitIdx;
        [SerializeField] private Renderer moodLight;

        public override string ActionLabel => $"Present Keepsake to {objectName}";

        public void ConfigurePortrait(Stage61PortraitsController ctrl, int idx, string title, string desc, Renderer lightRend)
        {
            controller = ctrl;
            portraitIdx = idx;
            moodLight = lightRend;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.8f;
        }

        public void SetCalm(bool calm)
        {
            if (moodLight == null) return;
            Material m = Application.isPlaying ? moodLight.material : moodLight.sharedMaterial;
            m.color = calm ? Palette.EmeraldSuccess : Palette.DangerRed;
        }

        public override void Interact(InteractionManager manager)
        {
            controller?.TryOfferToPortrait(portraitIdx, this);
        }
    }
}
