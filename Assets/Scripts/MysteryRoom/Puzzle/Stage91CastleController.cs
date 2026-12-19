using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage91CastleController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage91_k1";
        public const string Key2Id = "key_stage91_k2";
        public const string Key3Id = "key_stage91_k3";
        public const string Key4Id = "key_stage91_k4";

        [SerializeField] private KeyItem key1Item, key2Item, key3Item, key4Item;

        private bool chessSolved, paintSolved, blocksSolved, crownSolved;
        private readonly int[] blockPos = { 0, 1, 0 }; // Target {1, 0, 1}
        private int jewelStep; // 0->1->2->3 (Ruby, Emerald, Sapphire, Diamond)
        private TextMeshProUGUI hudTxt;

        public bool AllSolved => chessSolved && paintSolved && blocksSolved && crownSolved;

        public void ConfigureCastle(KeyItem k1, KeyItem k2, KeyItem k3, KeyItem k4)
        {
            key1Item = k1; key2Item = k2; key3Item = k3; key4Item = k4;
            key1Item?.SetRevealed(false); key2Item?.SetRevealed(false); key3Item?.SetRevealed(false); key4Item?.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(91))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(91, "chess")) { chessSolved = true; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(91, "paint")) { paintSolved = true; key2Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(91, "blocks")) { blocksSolved = true; key3Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(91, "crown")) { crownSolved = true; jewelStep = 4; key4Item?.SetRevealed(true); }
            }
            EnsureHud(); RefreshUi();
        }

        public bool SolveRoyalChess()
        {
            if (chessSolved) return true;
            chessSolved = true; SaveManager.Instance?.RecordPuzzleSolved(91, "chess");
            key1Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
            UIManager.Instance?.ShowToast("Royal Queen -> D8# Checkmate! Key #1 Revealed!", false, 3.4f);
            RefreshUi(); return true;
        }

        public bool InspectPainting(int idx)
        {
            if (paintSolved) return true;
            if (idx == 2)
            {
                paintSolved = true; SaveManager.Instance?.RecordPuzzleSolved(91, "paint");
                key2Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Royal Sovereign Portrait (#3) Swung Open -> Key #2!", false, 3.4f);
                RefreshUi(); return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.Inspect);
            UIManager.Instance?.ShowToast($"Painting #{idx + 1}: Crown Clue = Ruby -> Emerald -> Sapphire -> Diamond.", false, 2.5f);
            return false;
        }

        public void SlideBlock(int idx)
        {
            if (blocksSolved || idx < 0 || idx >= 3) return;
            blockPos[idx] = (blockPos[idx] + 1) % 2;
            AudioManager.Instance?.PlaySfx(SfxType.StoneGrind);
            if (blockPos[0] == 1 && blockPos[1] == 0 && blockPos[2] == 1)
            {
                blocksSolved = true; SaveManager.Instance?.RecordPuzzleSolved(91, "blocks");
                key3Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Castle Stone Masonry Matched (1-0-1) -> Key #3!", false, 3.4f);
            }
            RefreshUi();
        }

        public bool SocketJewel(int idx)
        {
            if (crownSolved) return true;
            if (idx == jewelStep)
            {
                jewelStep++; AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                if (jewelStep >= 4)
                {
                    crownSolved = true; SaveManager.Instance?.RecordPuzzleSolved(91, "crown");
                    key4Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("Royal Crown Completed! Display Case Revealed Key #4!", false, 3.6f);
                }
                RefreshUi(); return true;
            }
            jewelStep = 0; AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz); RefreshUi(); return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (!chessSolved) return "Interact with the Royal Chess Table to move Queen -> D8#.";
            if (!paintSolved) return "Inspect Royal Painting #3 (Sovereign Portrait).";
            if (!blocksSolved) return "Slide Stone Blocks #1, #2, #3 once each to match 1-0-1.";
            if (!crownSolved) return $"Socket Crown Jewels in painting order: Ruby(0)->Emerald(1)->Sapphire(2)->Diamond(3) (next: #{jewelStep + 1}).";
            return "Insert all 4 Royal Keys into the Castle Master Locker.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = $"CHESS:{(chessSolved ? "OK" : "..")} | PORTRAIT:{(paintSolved ? "OK" : "..")} | STONES:{blockPos[0]}-{blockPos[1]}-{blockPos[2]} | JEWELS:{jewelStep}/4";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>(); Transform hud = c != null ? c.transform.Find("HUDPanel") : null; if (hud == null) return;
            var card = new GameObject("Stage91HudCard", typeof(RectTransform), typeof(Image)); card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>(); rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f); rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(620f, 134f);
            card.GetComponent<Image>().color = new Color(0.15f, 0.06f, 0.08f, 0.92f); card.AddComponent<Outline>().effectColor = Palette.CastleCrimson;
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI)); t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 14.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;
            for (int i = 0; i < 3; i++) { int b = i; MakeBtn(card.transform, $"SB{i}", new Vector2(-190f + i * 115f, -34f), new Vector2(105f, 52f), $"STONE {i + 1}", () => SlideBlock(b)); }
            MakeBtn(card.transform, "Jwl", new Vector2(175f, -34f), new Vector2(180f, 52f), "NEXT JEWEL", () => SocketJewel(jewelStep));
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button)); g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.28f, 0.12f, 0.16f, 0.96f); g.AddComponent<Outline>().effectColor = Palette.BrassAccent; g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI)); t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 15f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
