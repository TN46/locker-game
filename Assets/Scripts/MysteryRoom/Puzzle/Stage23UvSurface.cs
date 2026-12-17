using TMPro;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage23UvSurface : InteractiveObject
    {
        [SerializeField] private Stage23InvisibleInkController controller;
        [SerializeField] private string surfaceName = "Desk Blotter";
        [SerializeField] private string hiddenInkText = "7";
        [SerializeField] private bool isDecoy = false;
        [SerializeField] private TextMeshPro uvWorldText;

        private bool isDiscovered;

        public bool IsDecoy => isDecoy;
        public bool IsDiscovered => isDiscovered;
        public string HiddenInkText => hiddenInkText;
        public override string ActionLabel => $"Scan {surfaceName} with UV";

        public void ConfigureUvSurface(Stage23InvisibleInkController ctrl, string sName, string ink, bool decoy, TextMeshPro tmp)
        {
            controller = ctrl; surfaceName = sName; hiddenInkText = ink; isDecoy = decoy; uvWorldText = tmp;
            objectName = sName; canInspect = false; maxInteractDistance = 3.8f;
            if (uvWorldText != null) uvWorldText.gameObject.SetActive(false);
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null || !controller.IsUvCollected || !controller.IsUvOn)
            {
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                UIManager.Instance?.ShowToast("Collect and switch ON the UV Flashlight first!", true);
                return;
            }
            RevealWithUv();
        }

        public void RevealWithUv()
        {
            isDiscovered = true;
            if (uvWorldText != null)
            {
                uvWorldText.gameObject.SetActive(true);
                uvWorldText.text = hiddenInkText;
                uvWorldText.color = isDecoy ? Palette.PewterText : Palette.UvViolet;
            }
            AudioManager.Instance?.PlaySfx(SfxType.Inspect);
            controller?.NotifySurfaceScanned(this);
        }
    }
}
