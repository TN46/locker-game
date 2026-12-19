using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage69LocksmithController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string KeyId = "key_stage69_master";
        public static readonly int[] DialCodes = { 104, 318, 529, 740 }; // Target: 529
        private static readonly int[] SymbolOrder = { 0, 1, 2 }; // Moon -> Star -> Sun
        private static readonly int[] PinOrder = { 2, 4, 1, 3 };

        [SerializeField] private KeyItem masterKey;

        private int dialIdx = 0;
        private bool phase1Done;
        private int symbolStep = 0;
        private bool phase2Done;
        private int pinStep = 0;
        private bool phase3Done;
        private TextMeshProUGUI hudTxt;

        public bool Phase1Done => phase1Done;
        public bool Phase2Done => phase2Done;
        public bool Phase3Done => phase3Done;

        public void ConfigureGauntlet(KeyItem keyItem)
        {
            masterKey = keyItem;
            if (masterKey != null) masterKey.SetRevealed(false);
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public void StepMechDial()
        {
            if (phase1Done) return;
            dialIdx = (dialIdx + 1) % DialCodes.Length;
            AudioManager.Instance?.PlaySfx(SfxType.ButtonClick);
            if (DialCodes[dialIdx] == 529)
            {
                phase1Done = true;
                AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                UIManager.Instance?.ShowToast("Lock 1 Tumbler Open (529)! Phase 2 Symbols Unlocked!", false, 2.8f);
            }
            RefreshUi();
        }

        public bool PressSymbol(int symIdx)
        {
            if (!phase1Done) { UIManager.Instance?.ShowToast("Crack Mechanical Lock 1 (529) first!", true); AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz); return false; }
            if (phase2Done) return true;
            if (symIdx == SymbolOrder[symbolStep])
            {
                symbolStep++;
                AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                if (symbolStep >= 3)
                {
                    phase2Done = true;
                    UIManager.Instance?.ShowToast("Lock 2 Celestial Open! Phase 3 Pin Sequence (2-4-1-3)!", false, 3.0f);
                }
                RefreshUi();
                return true;
            }
            symbolStep = 0;
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Wrong Symbol Order! Needs Moon -> Star -> Sun.", true, 2.4f);
            RefreshUi();
            return false;
        }

        public bool PressSequencePin(int pin)
        {
            if (!phase2Done) { UIManager.Instance?.ShowToast("Finish Lock 1 & Lock 2 first!", true); AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz); return false; }
            if (phase3Done) return true;
            if (pin == PinOrder[pinStep])
            {
                pinStep++;
                AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                if (pinStep >= 4)
                {
                    phase3Done = true;
                    if (masterKey != null) masterKey.SetRevealed(true);
                    AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("ALL 3 LOCKS CONQUERED! Collect the Master Locksmith Key!", false, 4.0f);
                }
                RefreshUi();
                return true;
            }
            pinStep = 0;
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Pin Triggered Reset! Required sequence: 2 - 4 - 1 - 3.", true, 2.5f);
            RefreshUi();
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (phase3Done)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeyId))
                    return "Pick up the Locksmith's Master Key from the central chest.";
                return "Use the Locksmith's Master Key to unlock Stage 69 Locker.";
            }
            if (!phase1Done)
                return level == 1 ? "Inspect the Blueprint Desk for Lock 1's 3-digit tumbler setting." : "Step the Mechanical Dial to 529.";
            if (!phase2Done)
                return level == 1 ? "Press the Celestial Symbols in sky order." : $"Press Symbol #{symbolStep + 1} (Order: Moon -> Star -> Sun).";
            return level == 1 ? "Enter the 4-pin tumbler sequence on the right bank." : $"Press Sequence Pin {PinOrder[pinStep]} next (2 -> 4 -> 1 -> 3).";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = phase3Done
                ? "GAUNTLET CLEARED — Collect Locksmith Key!"
                : $"L1(529):{(phase1Done ? "OK" : DialCodes[dialIdx].ToString())} | L2(Sym):{symbolStep}/3 | L3(Pin):{pinStep}/4";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage69HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(620f, 134f);
            card.GetComponent<Image>().color = new Color(0.11f, 0.10f, 0.08f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.BrassAccent;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "D", new Vector2(-240f, -34f), new Vector2(96f, 52f), "DIAL+", () => StepMechDial());
            MakeBtn(card.transform, "S0", new Vector2(-140f, -34f), new Vector2(82f, 52f), "MOON", () => PressSymbol(0));
            MakeBtn(card.transform, "S1", new Vector2(-54f, -34f), new Vector2(82f, 52f), "STAR", () => PressSymbol(1));
            MakeBtn(card.transform, "S2", new Vector2(32f, -34f), new Vector2(76f, 52f), "SUN", () => PressSymbol(2));
            MakeBtn(card.transform, "P1", new Vector2(114f, -34f), new Vector2(50f, 52f), "1", () => PressSequencePin(1));
            MakeBtn(card.transform, "P2", new Vector2(168f, -34f), new Vector2(50f, 52f), "2", () => PressSequencePin(2));
            MakeBtn(card.transform, "P3", new Vector2(222f, -34f), new Vector2(50f, 52f), "3", () => PressSequencePin(3));
            MakeBtn(card.transform, "P4", new Vector2(276f, -34f), new Vector2(50f, 52f), "4", () => PressSequencePin(4));
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.20f, 0.22f, 0.28f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 14.5f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
