using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage57CarnivalController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string KeyId = "key_stage57_carnival";
        public const int TruthBoothIndex = 2; // Booth 3 (0-based 2)

        [SerializeField] private KeyItem rewardKey;
        private bool isSolved;
        private TextMeshProUGUI hudTxt;

        public bool IsSolved => isSolved;

        public void ConfigureCarnival(KeyItem keyItem)
        {
            rewardKey = keyItem;
            if (rewardKey != null) rewardKey.SetRevealed(false);
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi("Inspect all 3 booths, deduce the Truth-Teller, then claim the key!");
        }

        public bool SelectBooth(int boothIdx, string quote = "")
        {
            if (isSolved) return true;
            if (boothIdx == TruthBoothIndex)
            {
                isSolved = true;
                if (rewardKey != null) rewardKey.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Correct Deduction! Ringmaster Booth 3 revealed the Master Key!", false, 3.8f);
                RefreshUi("BOOTH 3 VERIFIED — Collect Master Carnival Key!");
                return true;
            }

            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            string trapMsg = boothIdx == 0
                ? "Booby-trapped! Red Clown always LIES!"
                : "Half-truth trick! Mystic alternates truth and lies!";
            UIManager.Instance?.ShowToast(trapMsg, true, 2.8f);
            RefreshUi(trapMsg);
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (isSolved)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeyId))
                    return "Collect the Carnival Master Key beside Booth 3.";
                return "Insert the Carnival Master Key into the locker keyhole.";
            }
            if (level == 1) return "Read the Carnival Rules Poster: one booth always tells truth, one always lies, one alternates.";
            if (level == 2) return "Booth 1 claims 'I never lie' (contradiction -> Liar). Check which booth confirms where the key is honestly.";
            return "Select Gold Ringmaster Booth #3 to unlock the Master Key.";
        }

        private void RefreshUi(string msg)
        {
            if (hudTxt != null) hudTxt.text = $"CARNIVAL OF LIES | {msg}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage57HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -96f); rt.sizeDelta = new Vector2(600f, 76f);
            card.GetComponent<Image>().color = new Color(0.14f, 0.06f, 0.12f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;
        }
    }
}
