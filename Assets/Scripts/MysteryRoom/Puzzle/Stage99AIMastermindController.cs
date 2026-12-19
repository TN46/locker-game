using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage99AIMastermindController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage99_k1";
        public const string Key2Id = "key_stage99_k2";
        public const string Key3Id = "key_stage99_k3";
        public const string Key4Id = "key_stage99_k4";
        private static readonly int[] MemOrder = { 6, 2, 9, 4 };

        [SerializeField] private KeyItem key1Item, key2Item, key3Item, key4Item;
        private int memStep, holoStep, termStep;
        private readonly int[] grid = { 0, 1, 0 }; // Target {1, 0, 1}
        private bool memSolved, holoSolved, gridSolved, termSolved;
        private TextMeshProUGUI hudTxt;

        public bool AllSolved => memSolved && holoSolved && gridSolved && termSolved;

        public void ConfigureAI(KeyItem k1, KeyItem k2, KeyItem k3, KeyItem k4)
        {
            key1Item = k1; key2Item = k2; key3Item = k3; key4Item = k4;
            key1Item?.SetRevealed(false); key2Item?.SetRevealed(false); key3Item?.SetRevealed(false); key4Item?.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(99))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(99, "mem")) { memSolved = true; memStep = 4; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(99, "holo")) { holoSolved = true; holoStep = 3; key2Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(99, "grid")) { gridSolved = true; key3Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(99, "term")) { termSolved = true; termStep = 4; key4Item?.SetRevealed(true); }
            }
            EnsureHud(); RefreshUi();
        }

        public bool EnterMemoryDigit(int d)
        {
            if (memSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.KeypadBeep);
            if (d == MemOrder[memStep])
            {
                memStep++;
                if (memStep >= 4)
                {
                    memSolved = true; SaveManager.Instance?.RecordPuzzleSolved(99, "mem");
                    key1Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("AI Memory Sequence (6-2-9-4) Verified -> Key #1!", false, 3.6f);
                }
                RefreshUi(); return true;
            }
            memStep = 0; AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz); RefreshUi(); return false;
        }

        public bool ShootHoloTarget(int idx)
        {
            if (holoSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.Gunshot);
            if (idx == holoStep)
            {
                holoStep++;
                if (holoStep >= 3)
                {
                    holoSolved = true; SaveManager.Instance?.RecordPuzzleSolved(99, "holo");
                    key2Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("Holo Defense Eliminated -> Key #2!", false, 3.6f);
                }
                RefreshUi(); return true;
            }
            holoStep = 0; AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz); RefreshUi(); return false;
        }

        public void ToggleCircuitNode(int idx)
        {
            if (gridSolved || idx < 0 || idx >= 3) return;
            grid[idx] = (grid[idx] + 1) % 2; AudioManager.Instance?.PlaySfx(SfxType.SparkZap);
            if (grid[0] == 1 && grid[1] == 0 && grid[2] == 1)
            {
                gridSolved = true; SaveManager.Instance?.RecordPuzzleSolved(99, "grid");
                key3Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                UIManager.Instance?.ShowToast("AI Core Grid Energized (1-0-1) -> Key #3!", false, 3.6f);
            }
            RefreshUi();
        }

        public bool AccessTerminal(int idx)
        {
            if (termSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.HologramLock);
            if (idx == termStep)
            {
                termStep++;
                if (termStep >= 4)
                {
                    termSolved = true; SaveManager.Instance?.RecordPuzzleSolved(99, "term");
                    key4Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("4 Connected AI Terminals Hacked -> Key #4!", false, 3.6f);
                }
                RefreshUi(); return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz); return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (!memSolved) return $"Repeat AI screen numbers: 6 -> 2 -> 9 -> 4 (next: {MemOrder[memStep]}).";
            if (!holoSolved) return $"Shoot Hologram Targets in order #1 -> #2 -> #3 (next: #{holoStep + 1}).";
            if (!gridSolved) return "Toggle Digital Grid Nodes 1, 2, 3 once each (Target: 1-0-1).";
            if (!termSolved) return $"Access Connected AI Terminals in order 1 -> 2 -> 3 -> 4 (next: #{termStep + 1}).";
            return "Insert all 4 AI Keys into the Holographic Master Vault.";
        }

        private void RefreshUi()
        {
            if (hudTxt != null) hudTxt.text = $"AI MEM(6294):{memStep}/4 | HOLO:{holoStep}/3 | GRID:{grid[0]}-{grid[1]}-{grid[2]} | TERM:{termStep}/4";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>(); Transform hud = c != null ? c.transform.Find("HUDPanel") : null; if (hud == null) return;
            var card = new GameObject("Stage99HudCard", typeof(RectTransform), typeof(Image)); card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>(); rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f); rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(620f, 134f);
            card.GetComponent<Image>().color = new Color(0.05f, 0.06f, 0.14f, 0.92f); card.AddComponent<Outline>().effectColor = Palette.CyberNeon;
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI)); t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 14.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.CyberNeon; hudTxt.alignment = TextAlignmentOptions.Center;
            MakeBtn(card.transform, "Mem", new Vector2(-190f, -34f), new Vector2(165f, 52f), "MEM DIGIT", () => EnterMemoryDigit(MemOrder[memStep % 4]));
            MakeBtn(card.transform, "Hol", new Vector2(0f, -34f), new Vector2(165f, 52f), "SHOOT HOLO", () => ShootHoloTarget(holoStep));
            MakeBtn(card.transform, "Trm", new Vector2(190f, -34f), new Vector2(165f, 52f), "HACK TERM", () => AccessTerminal(termStep));
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button)); g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.10f, 0.14f, 0.30f, 0.96f); g.AddComponent<Outline>().effectColor = Palette.CyberNeon; g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI)); t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 15f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
