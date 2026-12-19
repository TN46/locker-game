using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage96MasterLocksController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage96_k1";
        public const string Key2Id = "key_stage96_k2";
        public const string Key3Id = "key_stage96_k3";
        public const string Key4Id = "key_stage96_k4";
        private static readonly int[] TargetOrder = { 10, 20, 30 };

        [SerializeField] private KeyItem key1Item, key2Item, key3Item, key4Item;
        private bool mathSolved, shootSolved, searchSolved, chainSolved;
        private int shootStep, chainStep;
        private TextMeshProUGUI hudTxt;

        public bool AllSolved => mathSolved && shootSolved && searchSolved && chainSolved;

        public void ConfigureMasterLocks(KeyItem k1, KeyItem k2, KeyItem k3, KeyItem k4)
        {
            key1Item = k1; key2Item = k2; key3Item = k3; key4Item = k4;
            key1Item?.SetRevealed(false); key2Item?.SetRevealed(false); key3Item?.SetRevealed(false); key4Item?.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(96))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(96, "math")) { mathSolved = true; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(96, "shoot")) { shootSolved = true; shootStep = 3; key2Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(96, "search")) { searchSolved = true; key3Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(96, "chain")) { chainSolved = true; chainStep = 4; key4Item?.SetRevealed(true); }
            }
            EnsureHud(); RefreshUi();
        }

        public bool SolveMath(int ans)
        {
            if (mathSolved) return true;
            if (ans == 52)
            {
                mathSolved = true; SaveManager.Instance?.RecordPuzzleSolved(96, "math");
                key1Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Equation (15x4 - 8 = 52) Solved -> Key #1!", false, 3.6f);
                RefreshUi(); return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz); return false;
        }

        public bool ShootTarget(int val)
        {
            if (shootSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.Gunshot);
            if (val == TargetOrder[shootStep])
            {
                shootStep++;
                if (shootStep >= 3)
                {
                    shootSolved = true; SaveManager.Instance?.RecordPuzzleSolved(96, "shoot");
                    key2Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("Targets 10 -> 20 -> 30 Cleared -> Key #2!", false, 3.6f);
                }
                RefreshUi(); return true;
            }
            shootStep = 0; AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz); RefreshUi(); return false;
        }

        public bool SearchCabinet(int idx)
        {
            if (searchSolved) return true;
            if (idx == 2)
            {
                searchSolved = true; SaveManager.Instance?.RecordPuzzleSolved(96, "search");
                key3Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Cabinet #3 Secret Latch -> Key #3!", false, 3.6f);
                RefreshUi(); return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.Inspect); return false;
        }

        public bool InspectChainClue(int idx)
        {
            if (chainSolved) return true;
            if (idx == chainStep)
            {
                chainStep++; AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                if (chainStep >= 4)
                {
                    chainSolved = true; SaveManager.Instance?.RecordPuzzleSolved(96, "chain");
                    key4Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("4-Stage Connected Clues Completed -> Key #4!", false, 3.6f);
                }
                RefreshUi(); return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz); return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (!mathSolved) return "Solve (15x4) - 8 = 52 on the Math Screen.";
            if (!shootSolved) return $"Shoot Targets 10 -> 20 -> 30 (next: {TargetOrder[shootStep]}).";
            if (!searchSolved) return "Search Storage Cabinet #3.";
            if (!chainSolved) return $"Inspect Connected Clue #{chainStep + 1} next (1 -> 2 -> 3 -> 4).";
            return "Insert all 4 Keys into the Master Vault.";
        }

        private void RefreshUi()
        {
            if (hudTxt != null) hudTxt.text = $"MATH:{(mathSolved ? "OK" : "..")} | SHOT:{shootStep}/3 | CAB#3:{(searchSolved ? "OK" : "..")} | CLUES:{chainStep}/4";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>(); Transform hud = c != null ? c.transform.Find("HUDPanel") : null; if (hud == null) return;
            var card = new GameObject("Stage96HudCard", typeof(RectTransform), typeof(Image)); card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>(); rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f); rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(620f, 134f);
            card.GetComponent<Image>().color = new Color(0.10f, 0.11f, 0.14f, 0.92f); card.AddComponent<Outline>().effectColor = Palette.BrassHighlight;
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI)); t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;
            MakeBtn(card.transform, "M", new Vector2(-190f, -34f), new Vector2(160f, 52f), "SOLVE (52)", () => SolveMath(52));
            MakeBtn(card.transform, "S", new Vector2(0f, -34f), new Vector2(160f, 52f), "SHOOT NEXT", () => ShootTarget(TargetOrder[shootStep % 3]));
            MakeBtn(card.transform, "C", new Vector2(190f, -34f), new Vector2(160f, 52f), "CLUE CHAIN", () => InspectChainClue(chainStep));
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button)); g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.18f, 0.22f, 0.30f, 0.96f); g.AddComponent<Outline>().effectColor = Palette.BrassAccent; g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI)); t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 15f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
