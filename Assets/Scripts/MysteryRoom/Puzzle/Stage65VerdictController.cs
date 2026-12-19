using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage65VerdictController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string KeyId = "key_stage65_verdict";
        public static readonly string[] Suspects = { "Butler", "Accountant", "Chauffeur" };
        public static readonly string[] Exhibits = { "Torn Ledger", "Forged Receipt", "Muddy Boot" };
        public static readonly string[] Times = { "08:00 AM", "10:15 Watch", "11:30 PM" };

        [SerializeField] private KeyItem rewardKey;

        private int suspectIdx = 0; // Target: 1 (Accountant)
        private int exhibitIdx = 0; // Target: 1 (Forged Receipt)
        private int timeIdx = 0;    // Target: 1 (10:15 Watch)
        private bool isSolved;
        private TextMeshProUGUI hudTxt;

        public bool IsSolved => isSolved;

        public void ConfigureVerdict(KeyItem keyItem)
        {
            rewardKey = keyItem;
            if (rewardKey != null) rewardKey.SetRevealed(false);
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public void CycleSuspect() { if (isSolved) return; suspectIdx = (suspectIdx + 1) % 3; AudioManager.Instance?.PlaySfx(SfxType.ButtonClick); RefreshUi(); }
        public void CycleExhibit() { if (isSolved) return; exhibitIdx = (exhibitIdx + 1) % 3; AudioManager.Instance?.PlaySfx(SfxType.ButtonClick); RefreshUi(); }
        public void CycleTime() { if (isSolved) return; timeIdx = (timeIdx + 1) % 3; AudioManager.Instance?.PlaySfx(SfxType.ButtonClick); RefreshUi(); }

        public bool SubmitVerdict(int s, int e, int t)
        {
            if (isSolved) return true;
            suspectIdx = Mathf.Clamp(s, 0, 2);
            exhibitIdx = Mathf.Clamp(e, 0, 2);
            timeIdx = Mathf.Clamp(t, 0, 2);
            return SubmitVerdict();
        }

        public bool SubmitVerdict()
        {
            if (isSolved) return true;
            if (suspectIdx == 1 && exhibitIdx == 1 && timeIdx == 1)
            {
                isSolved = true;
                if (rewardKey != null) rewardKey.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.GavelStrike);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("GUILTY VERDICT PROVEN! Judge's Secret Vault Opened!", false, 4.0f);
                RefreshUi();
                return true;
            }

            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Insufficient Case Proof! Cross-check the Accountant's alibi contradiction.", true, 2.8f);
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (isSolved)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeyId))
                    return "Pick up the Judge's Vault Key behind the bench.";
                return "Insert the Judge's Vault Key into the locker keyhole.";
            }
            if (level == 1) return "Read all suspect statements and exhibits on the courtroom desk to spot a time contradiction.";
            if (level == 2) return "The Accountant claimed he stayed away all morning, yet signed the Forged Receipt at 10:15.";
            return "Select: Accountant + Forged Receipt + 10:15 Watch, then press DELIVER VERDICT.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = isSolved
                ? "VERDICT DELIVERED — Collect Judge's Vault Key!"
                : $"CASE: {Suspects[suspectIdx]} | {Exhibits[exhibitIdx]} | {Times[timeIdx]}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage65HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(620f, 134f);
            card.GetComponent<Image>().color = new Color(0.14f, 0.08f, 0.06f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.CourtroomMahog;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "SusBtn", new Vector2(-215f, -34f), new Vector2(132f, 52f), "SUSPECT", () => CycleSuspect());
            MakeBtn(card.transform, "ExhBtn", new Vector2(-72f, -34f), new Vector2(132f, 52f), "EXHIBIT", () => CycleExhibit());
            MakeBtn(card.transform, "TimBtn", new Vector2(72f, -34f), new Vector2(132f, 52f), "TIME", () => CycleTime());
            MakeBtn(card.transform, "VerBtn", new Vector2(215f, -34f), new Vector2(138f, 52f), "VERDICT!", () => SubmitVerdict());
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.24f, 0.16f, 0.12f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 15.5f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
