using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage85MathLabController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage85_k1";
        public const string Key2Id = "key_stage85_k2";
        public const string Key3Id = "key_stage85_k3";
        private static readonly int[] EqOptions = { 12, 24, 28, 32 }; // 3x+2 at x=4 => y=14 => z=y*2 => 28
        private static readonly int[] SeqOptions = { 7, 8, 9, 10 }; // Fib: 1,1,2,3,5,?,13 -> 8
        private static readonly int[] WeightCombos = { 11, 14, 18, 22 }; // Target: 18kg (5+6+7)

        [SerializeField] private KeyItem key1Item;
        [SerializeField] private KeyItem key2Item;
        [SerializeField] private KeyItem key3Item;

        private int eqIdx, seqIdx, wtIdx;
        private bool eqSolved, seqSolved, scaleSolved;
        private TextMeshProUGUI hudTxt;

        public bool EqSolved => eqSolved;
        public bool SeqSolved => seqSolved;
        public bool ScaleSolved => scaleSolved;

        public void ConfigureMathLab(KeyItem k1, KeyItem k2, KeyItem k3)
        {
            key1Item = k1;
            key2Item = k2;
            key3Item = k3;
            if (key1Item != null) key1Item.SetRevealed(false);
            if (key2Item != null) key2Item.SetRevealed(false);
            if (key3Item != null) key3Item.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(85))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(85, "eq")) { eqSolved = true; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(85, "seq")) { seqSolved = true; key2Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(85, "scale")) { scaleSolved = true; key3Item?.SetRevealed(true); }
            }
            EnsureHud();
            RefreshUi();
        }

        public void OpenEqModal() { StepEquationAnswer(); }
        public void OpenSeqModal() { StepSequenceAnswer(); }

        public bool StepEquationAnswer(int? explicitValue = null)
        {
            if (eqSolved) return true;
            if (!explicitValue.HasValue) eqIdx = (eqIdx + 1) % EqOptions.Length;
            int val = explicitValue ?? EqOptions[eqIdx];
            AudioManager.Instance?.PlaySfx(SfxType.ButtonClick);
            if (val == 28)
            {
                eqSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(85, "eq");
                if (key1Item != null) key1Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("3-Step Equation Solved (z=28)! Drawer Revealed Key #1!", false, 3.6f);
            }
            RefreshUi();
            return eqSolved;
        }

        public bool StepSequenceAnswer(int? explicitValue = null)
        {
            if (seqSolved) return true;
            if (!explicitValue.HasValue) seqIdx = (seqIdx + 1) % SeqOptions.Length;
            int val = explicitValue ?? SeqOptions[seqIdx];
            AudioManager.Instance?.PlaySfx(SfxType.ButtonClick);
            if (val == 8)
            {
                seqSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(85, "seq");
                if (key2Item != null) key2Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Sequence Value = 8 Correct! Key #2 Unlocked!", false, 3.6f);
            }
            RefreshUi();
            return seqSolved;
        }

        public bool CycleScaleTotal(int? explicitWeight = null)
        {
            if (scaleSolved) return true;
            if (!explicitWeight.HasValue) wtIdx = (wtIdx + 1) % WeightCombos.Length;
            int val = explicitWeight ?? WeightCombos[wtIdx];
            AudioManager.Instance?.PlaySfx(SfxType.StoneGrind);
            if (val == 18)
            {
                scaleSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(85, "scale");
                if (key3Item != null) key3Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Scale Balanced at 18kg! Key #3 Released!", false, 3.6f);
            }
            RefreshUi();
            return scaleSolved;
        }

        public string GetGraduatedHint(int level)
        {
            if (!eqSolved) return "Solve x=4 -> y=3x+2=14 -> z=2y -> select 28.";
            if (!seqSolved) return "Sequence is Fibonacci (1, 1, 2, 3, 5, ?, 13) -> select 8.";
            if (!scaleSolved) return "Set the Mechanical Weight Scale to 18kg.";
            return "Insert all 3 Math Lab Keys into the Digital Vault.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = $"EQ(z=28): {(eqSolved ? "OK" : EqOptions[eqIdx].ToString())} | FIB(?): {(seqSolved ? "OK" : SeqOptions[seqIdx].ToString())} | SCALE(18kg): {(scaleSolved ? "OK" : WeightCombos[wtIdx] + "kg")}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage85HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(620f, 134f);
            card.GetComponent<Image>().color = new Color(0.06f, 0.12f, 0.18f, 0.92f);
            card.AddComponent<Outline>().effectColor = Palette.CyberNeon;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.CyberNeon; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "EqBtn", new Vector2(-190f, -34f), new Vector2(170f, 52f), "STEP EQ (z)", () => StepEquationAnswer());
            MakeBtn(card.transform, "SeqBtn", new Vector2(0f, -34f), new Vector2(170f, 52f), "STEP FIB (?)", () => StepSequenceAnswer());
            MakeBtn(card.transform, "WtBtn", new Vector2(190f, -34f), new Vector2(170f, 52f), "WEIGHT (kg)", () => CycleScaleTotal());
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.10f, 0.22f, 0.32f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.CyberNeon;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 15.5f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
