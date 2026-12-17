using TMPro;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage25MirrorCloneController : MonoBehaviour
    {
        public const string DoorCode = "6419";
        public const string KeyId = "key_stage25_mirror";

        [SerializeField] private Stage25CloneMirror[] mirrors = new Stage25CloneMirror[4];
        [SerializeField] private PasswordLockController doorKeypad;
        [SerializeField] private Transform secretDoorPivot;
        [SerializeField] private KeyItem secretKey;

        private bool mirrorsAligned;
        private bool doorOpened;
        private TextMeshProUGUI hudStatusTxt;

        public bool MirrorsAligned => mirrorsAligned;
        public bool DoorOpened => doorOpened;

        public void ConfigureMirrorClone(Stage25CloneMirror[] arr, PasswordLockController keypad, Transform doorPivot, KeyItem keyItem)
        {
            mirrors = arr;
            doorKeypad = keypad;
            secretDoorPivot = doorPivot;
            secretKey = keyItem;
            if (secretKey != null) secretKey.SetRevealed(false);
        }

        private void Start()
        {
            if (doorKeypad != null) doorKeypad.OnPasswordUnlocked += HandleSecretDoorUnlocked;
            EnsureHud();
            RefreshUi();
        }

        private void OnDestroy()
        {
            if (doorKeypad != null) doorKeypad.OnPasswordUnlocked -= HandleSecretDoorUnlocked;
        }

        public void OnMirrorRotated(Stage25CloneMirror m)
        {
            AudioManager.Instance?.PlaySfx(SfxType.MirrorRotate);
            CheckAlignment();
            RefreshUi();
        }

        public void AlignAllMirrorsForTest()
        {
            if (mirrors == null) return;
            for (int i = 0; i < mirrors.Length; i++)
            {
                if (mirrors[i] != null && !mirrors[i].IsDecoy)
                {
                    mirrors[i].SetAngleDirect(mirrors[i].TargetAngle);
                }
            }
            CheckAlignment();
            RefreshUi();
        }

        private void CheckAlignment()
        {
            if (mirrorsAligned || mirrors == null) return;
            for (int i = 0; i < mirrors.Length; i++)
            {
                if (mirrors[i] != null && !mirrors[i].IsAligned) return;
            }
            mirrorsAligned = true;
            AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
            StageObjectiveHUD.Instance?.SetStepCompleted(0);
            UIManager.Instance?.ShowToast("True Mirrors Aligned! Secret Door Code: 6419", false, 4.0f);
        }

        private void HandleSecretDoorUnlocked()
        {
            if (doorOpened) return;
            doorOpened = true;
            if (secretDoorPivot != null) secretDoorPivot.localRotation = Quaternion.Euler(0f, -95f, 0f);
            if (secretKey != null) secretKey.SetRevealed(true);
            StageObjectiveHUD.Instance?.SetStepCompleted(1);
            AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
            UIManager.Instance?.ShowToast("Secret Door opened! Collect the Key inside!", false, 3.2f);
            RefreshUi();
        }

        public string GetNextMirrorCloneHint()
        {
            if (!mirrorsAligned && mirrors != null)
            {
                for (int i = 0; i < mirrors.Length; i++)
                {
                    if (mirrors[i] != null && !mirrors[i].IsDecoy && !mirrors[i].IsAligned)
                        return $"Rotate Clone Mirror #{i + 1} to {mirrors[i].TargetAngle}° (ignore the Decoy mirror).";
                }
            }
            if (!doorOpened)
                return $"Your clue: Enter {DoorCode} on the Secret Door keypad.";
            if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeyId))
                return "Step inside the opened secret alcove and collect the Silver Mirror Key.";
            return "Insert the Silver Mirror Key into the locker keyhole.";
        }

        private void RefreshUi()
        {
            if (hudStatusTxt == null) return;
            if (doorOpened)
                hudStatusTxt.text = "MIRROR CLONE PUZZLE\nSecret Door Open — Collect Key";
            else if (mirrorsAligned)
                hudStatusTxt.text = "MIRRORS ALIGNED!\nReflection Code: 6419";
            else
            {
                int count = 0;
                if (mirrors != null)
                    for (int i = 0; i < mirrors.Length; i++)
                        if (mirrors[i] != null && !mirrors[i].IsDecoy && mirrors[i].IsAligned) count++;
                hudStatusTxt.text = $"CLONE MIRRORS ALIGNED: {count}/3\nAlign real mirrors; ignore decoy.";
            }
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("MirrorCloneCard", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -86f); rt.sizeDelta = new Vector2(360f, 64f);
            card.GetComponent<UnityEngine.UI.Image>().color = new Color(0.05f, 0.08f, 0.14f, 0.88f);
            var t = new GameObject("Txt", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudStatusTxt = t.GetComponent<TextMeshProUGUI>();
            hudStatusTxt.fontSize = 16f; hudStatusTxt.color = Palette.HoloCyan; hudStatusTxt.alignment = TextAlignmentOptions.Center;
        }
    }
}
