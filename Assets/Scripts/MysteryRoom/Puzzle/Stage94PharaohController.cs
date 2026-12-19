using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage94PharaohController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage94_k1";
        public const string Key2Id = "key_stage94_k2";
        public const string Key3Id = "key_stage94_k3";

        [SerializeField] private GameObject[] sandMounds = new GameObject[3];
        [SerializeField] private KeyItem key1Item, key2Item, key3Item;

        private bool sandSolved, glyphSolved, stoneSolved;
        private int glyphStep; // Ankh(0) -> Scarab(1) -> Eye(2)
        private readonly int[] tombBlocks = { 0, 0, 1 }; // Target {1, 1, 0}
        private TextMeshProUGUI hudTxt;

        public bool SandSolved => sandSolved;
        public bool GlyphSolved => glyphSolved;
        public bool StoneSolved => stoneSolved;

        public void ConfigurePharaoh(GameObject[] mounds, KeyItem k1, KeyItem k2, KeyItem k3)
        {
            sandMounds = mounds; key1Item = k1; key2Item = k2; key3Item = k3;
            key1Item?.SetRevealed(false); key2Item?.SetRevealed(false); key3Item?.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(94))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(94, "sand")) { sandSolved = true; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(94, "glyph")) { glyphSolved = true; glyphStep = 3; key2Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(94, "stone")) { stoneSolved = true; key3Item?.SetRevealed(true); }
            }
            EnsureHud(); RefreshUi();
        }

        public bool BrushSand(int idx)
        {
            if (sandSolved || idx < 0 || idx >= 3) return true;
            if (sandMounds != null && idx < sandMounds.Length && sandMounds[idx] != null) sandMounds[idx].SetActive(false);
            AudioManager.Instance?.PlaySfx(SfxType.ChiselBrush);
            if (idx == 1)
            {
                sandSolved = true; SaveManager.Instance?.RecordPuzzleSolved(94, "sand");
                key1Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Swept Desert Sand #2! Key #1 Unearthed!", false, 3.6f);
                RefreshUi(); return true;
            }
            UIManager.Instance?.ShowToast($"Sand Pile #{idx + 1} cleared — only pottery shards.", false, 2.0f);
            return false;
        }

        public bool TapHieroglyph(int idx)
        {
            if (glyphSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
            if (idx == glyphStep)
            {
                glyphStep++;
                if (glyphStep >= 3)
                {
                    glyphSolved = true; SaveManager.Instance?.RecordPuzzleSolved(94, "glyph");
                    key2Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("Hieroglyphs Decoded (Ankh-Scarab-Eye) -> Key #2!", false, 3.6f);
                }
                RefreshUi(); return true;
            }
            glyphStep = 0; AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz); RefreshUi(); return false;
        }

        public void SlideBlock(int idx)
        {
            if (stoneSolved || idx < 0 || idx >= 3) return;
            tombBlocks[idx] = (tombBlocks[idx] + 1) % 2; AudioManager.Instance?.PlaySfx(SfxType.StoneGrind);
            if (tombBlocks[0] == 1 && tombBlocks[1] == 1 && tombBlocks[2] == 0)
            {
                stoneSolved = true; SaveManager.Instance?.RecordPuzzleSolved(94, "stone");
                key3Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Pharaoh Stone Pattern Matched (1-1-0) -> Key #3!", false, 3.6f);
            }
            RefreshUi();
        }

        public string GetGraduatedHint(int level)
        {
            if (!sandSolved) return "Brush away Sand Mound #2 to uncover buried Key #1.";
            if (!glyphSolved) return "Activate Hieroglyphs in wall carving order: Ankh -> Scarab -> Eye.";
            if (!stoneSolved) return "Slide all 3 Tomb Stone Blocks once each (Target: 1-1-0).";
            return "Insert all 3 Pharaoh Keys into the Golden Stone Vault.";
        }

        private void RefreshUi()
        {
            if (hudTxt != null)
                hudTxt.text = $"SAND: {(sandSolved ? "Key #1" : "Sweep #2")} | GLYPHS: {glyphStep}/3 | BLOCKS: {tombBlocks[0]}-{tombBlocks[1]}-{tombBlocks[2]}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>(); Transform hud = c != null ? c.transform.Find("HUDPanel") : null; if (hud == null) return;
            var card = new GameObject("Stage94HudCard", typeof(RectTransform), typeof(Image)); card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>(); rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f); rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(620f, 134f);
            card.GetComponent<Image>().color = new Color(0.16f, 0.12f, 0.06f, 0.92f); card.AddComponent<Outline>().effectColor = Palette.PharaohSand;
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI)); t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;
            for (int i = 0; i < 3; i++) { int b = i; MakeBtn(card.transform, $"TB{i}", new Vector2(-175f + i * 175f, -34f), new Vector2(158f, 52f), $"BLOCK {i + 1}", () => SlideBlock(b)); }
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button)); g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.28f, 0.20f, 0.10f, 0.96f); g.AddComponent<Outline>().effectColor = Palette.PharaohSand; g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI)); t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 15.5f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
