using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage73ScientistController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage73_k1";
        public const string Key2Id = "key_stage73_k2";
        public static readonly string[] BottleIds = { "item_stage73_green", "item_stage73_red", "item_stage73_blue" };
        public static readonly string[] BottleNames = { "Emerald Catalyst", "Crimson Reagent", "Cobalt Solution" };
        // Order: Blue(2) -> Green(0) -> Red(1)
        private static readonly int[] MixOrder = { 2, 0, 1 };
        public const string EquationAnswer = "5837";

        [SerializeField] private KeyItem key1Item;
        [SerializeField] private KeyItem key2Item;
        [SerializeField] private Renderer chamberLiquidRenderer;

        private bool mathSolved;
        private int mixStep;
        private bool mixSolved;
        private TextMeshProUGUI hudTxt;
        private GameObject eqModal;
        private readonly int[] digits = { 0, 0, 0, 0 };
        private TextMeshProUGUI eqPreviewTxt;

        public bool MathSolved => mathSolved;
        public bool MixSolved => mixSolved;

        public void ConfigureLab(KeyItem k1, KeyItem k2, Renderer liquidRend)
        {
            key1Item = k1;
            key2Item = k2;
            chamberLiquidRenderer = liquidRend;
            if (key1Item != null) key1Item.SetRevealed(false);
            if (key2Item != null) key2Item.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(73))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(73, "math")) { mathSolved = true; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(73, "mix")) { mixSolved = true; key2Item?.SetRevealed(true); }
            }
            EnsureHud();
            RefreshUi();
        }

        public void OpenEquationModal()
        {
            if (eqModal != null) eqModal.SetActive(true);
            AudioManager.Instance?.PlaySfx(SfxType.Inspect);
        }

        public void StepEqDigit(int idx)
        {
            if (mathSolved || idx < 0 || idx >= 4) return;
            digits[idx] = (digits[idx] + 1) % 10;
            AudioManager.Instance?.PlaySfx(SfxType.KeypadBeep);
            if (eqPreviewTxt != null) eqPreviewTxt.text = $"{digits[0]} {digits[1]} {digits[2]} {digits[3]}";
        }

        public bool SubmitEquationsCode(string code = null)
        {
            if (mathSolved) return true;
            string test = code ?? $"{digits[0]}{digits[1]}{digits[2]}{digits[3]}";
            if (test == EquationAnswer)
            {
                mathSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(73, "math");
                if (key1Item != null) key1Item.SetRevealed(true);
                if (eqModal != null) eqModal.SetActive(false);
                AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                UIManager.Instance?.ShowToast("All 4 Equations Correct (5837)! Scientific Compartment Revealed Key #1!", false, 3.8f);
                RefreshUi();
                return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Incorrect Equation Code! Solve: 2+3 | 4x2 | 9-6 | 7+0", true, 2.8f);
            return false;
        }

        public bool PourSelectedBottle()
        {
            if (mixSolved) return true;
            int expectedBottle = MixOrder[mixStep];
            string sel = InventoryManager.Instance != null ? InventoryManager.Instance.SelectedKeyId : "";
            if (string.IsNullOrEmpty(sel))
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Collect the 3 liquid bottles on the bench and select one in Inventory!", true, 2.5f);
                return false;
            }
            return PourBottleIndex(System.Array.IndexOf(BottleIds, sel));
        }

        public bool PourBottleIndex(int bottleIdx)
        {
            if (mixSolved) return true;
            if (bottleIdx < 0 || bottleIdx >= 3) return false;
            if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(BottleIds[bottleIdx]))
            {
                UIManager.Instance?.ShowToast($"Collect {BottleNames[bottleIdx]} first!", true, 2.2f);
                return false;
            }

            if (bottleIdx == MixOrder[mixStep])
            {
                InventoryManager.Instance.MarkKeyUsed(BottleIds[bottleIdx]);
                mixStep++;
                SetLiquidColor(mixStep == 1 ? Palette.WireBlue : (mixStep == 2 ? Palette.LabEmerald : Palette.BrassHighlight));
                AudioManager.Instance?.PlaySfx(SfxType.WaterFlow);
                if (mixStep >= 3)
                {
                    mixSolved = true;
                    SaveManager.Instance?.RecordPuzzleSolved(73, "mix");
                    if (key2Item != null) key2Item.SetRevealed(true);
                    AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("Elixir Synthesized (Blue -> Green -> Red)! Key #2 Revealed!", false, 3.8f);
                }
                else
                {
                    UIManager.Instance?.ShowToast($"Mixed {BottleNames[bottleIdx]} ({mixStep}/3)", false, 2.0f);
                }
                RefreshUi();
                return true;
            }

            mixStep = 0;
            SetLiquidColor(Palette.CrimsonAlert);
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Volatile Reaction! Mixing sequence reset (Blue -> Green -> Red).", true, 2.6f);
            RefreshUi();
            return false;
        }

        private void SetLiquidColor(Color c)
        {
            if (chamberLiquidRenderer == null) return;
            Material m = Application.isPlaying ? chamberLiquidRenderer.material : chamberLiquidRenderer.sharedMaterial;
            m.color = c;
        }

        public string GetGraduatedHint(int level)
        {
            if (!mathSolved)
            {
                if (level == 1) return "Read the 4 equations on the laboratory blackboard (2+3, 4x2, 9-6, 7+0).";
                return level == 2 ? "Each equation yields one digit of the 4-digit compartment PIN." : $"Open Equations & submit {EquationAnswer}.";
            }
            if (!mixSolved)
            {
                int need = MixOrder[mixStep];
                if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(BottleIds[need]))
                    return $"Collect '{BottleNames[need]}' from the laboratory counter.";
                return level == 1
                    ? "Check the periodic bench note for mixing order."
                    : $"Pour '{BottleNames[need]}' into the Experiment Chamber next (Order: Blue -> Green -> Red).";
            }
            return "Insert both lab keys into the two illuminated keyholes on the Lab Locker.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = $"BLACKBOARD: {(mathSolved ? "Solved (5837)" : "Unsolved")} | CHEMICAL MIX: {mixStep}/3 (Blue->Green->Red)";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage73HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(610f, 134f);
            card.GetComponent<Image>().color = new Color(0.06f, 0.14f, 0.13f, 0.92f);
            card.AddComponent<Outline>().effectColor = Palette.LabEmerald;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "MathBtn", new Vector2(-135f, -34f), new Vector2(220f, 52f), "SOLVE EQUATIONS", OpenEquationModal);
            MakeBtn(card.transform, "PourBtn", new Vector2(135f, -34f), new Vector2(220f, 52f), "POUR SELECTED BOTTLE", () => PourSelectedBottle());

            eqModal = new GameObject("Stage73EqModal", typeof(RectTransform), typeof(Image));
            eqModal.transform.SetParent(c.transform, false);
            var ert = eqModal.GetComponent<RectTransform>();
            ert.anchorMin = new Vector2(0.5f, 0.5f); ert.anchorMax = new Vector2(0.5f, 0.5f); ert.sizeDelta = new Vector2(580f, 380f);
            eqModal.GetComponent<Image>().color = new Color(0.06f, 0.13f, 0.12f, 0.96f);
            eqModal.AddComponent<Outline>().effectColor = Palette.LabEmerald;

            var eqH = new GameObject("H", typeof(RectTransform), typeof(TextMeshProUGUI));
            eqH.transform.SetParent(eqModal.transform, false);
            var ehr = eqH.GetComponent<RectTransform>(); ehr.anchorMin = new Vector2(0.05f, 0.68f); ehr.anchorMax = new Vector2(0.95f, 0.94f); ehr.offsetMin = Vector2.zero; ehr.offsetMax = Vector2.zero;
            var eht = eqH.GetComponent<TextMeshProUGUI>(); eht.text = "A=2+3   B=4x2   C=9-6   D=7+0"; eht.fontSize = 22f; eht.fontStyle = FontStyles.Bold; eht.color = Palette.BrassHighlight; eht.alignment = TextAlignmentOptions.Center;

            var pv = new GameObject("P", typeof(RectTransform), typeof(TextMeshProUGUI));
            pv.transform.SetParent(eqModal.transform, false);
            var pvr = pv.GetComponent<RectTransform>(); pvr.anchorMin = new Vector2(0.1f, 0.45f); pvr.anchorMax = new Vector2(0.9f, 0.64f); pvr.offsetMin = Vector2.zero; pvr.offsetMax = Vector2.zero;
            eqPreviewTxt = pv.GetComponent<TextMeshProUGUI>(); eqPreviewTxt.text = "0 0 0 0"; eqPreviewTxt.fontSize = 32f; eqPreviewTxt.fontStyle = FontStyles.Bold; eqPreviewTxt.color = Color.white; eqPreviewTxt.alignment = TextAlignmentOptions.Center;

            for (int d = 0; d < 4; d++)
            {
                int idx = d;
                MakeBtn(eqModal.transform, $"D{d}", new Vector2(-165f + d * 110f, -40f), new Vector2(94f, 56f), $"SLOT {(char)('A' + d)}", () => StepEqDigit(idx));
            }
            MakeBtn(eqModal.transform, "SubEq", new Vector2(-95f, -128f), new Vector2(175f, 54f), "SUBMIT", () => SubmitEquationsCode());
            MakeBtn(eqModal.transform, "ClsEq", new Vector2(95f, -128f), new Vector2(150f, 54f), "CLOSE", () => eqModal.SetActive(false));
            eqModal.SetActive(false);
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.10f, 0.25f, 0.23f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 15.5f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
