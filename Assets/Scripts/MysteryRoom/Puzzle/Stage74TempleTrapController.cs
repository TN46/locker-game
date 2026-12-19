using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage74TempleTrapController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage74_k1";
        public const string Key2Id = "key_stage74_k2";
        // Exact 12-tile zigzag order across 3x4 floor grid: 0..11
        public static readonly int[] SafeTileOrder = { 0, 1, 2, 5, 4, 3, 6, 7, 8, 11, 10, 9 };

        [SerializeField] private Stage74TempleTrapNode[] tileNodes = new Stage74TempleTrapNode[12];
        [SerializeField] private Transform rotatingStatue;
        [SerializeField] private KeyItem key1Item;
        [SerializeField] private KeyItem key2Item;

        private int tileStep;
        private bool tilesSolved;
        private int statueAngleDeg; // Target 180
        private bool statueSolved;
        private TextMeshProUGUI hudTxt;

        public int TileStep => tileStep;
        public bool TilesSolved => tilesSolved;
        public bool StatueSolved => statueSolved;

        public void ConfigureTemple(Stage74TempleTrapNode[] nodes, Transform statue, KeyItem k1, KeyItem k2)
        {
            tileNodes = nodes;
            rotatingStatue = statue;
            key1Item = k1;
            key2Item = k2;
            if (key1Item != null) key1Item.SetRevealed(false);
            if (key2Item != null) key2Item.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(74))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(74, "tiles")) { tilesSolved = true; tileStep = 12; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(74, "statue")) { statueSolved = true; statueAngleDeg = 180; key2Item?.SetRevealed(true); }
            }
            EnsureHud();
            RefreshUi();
        }

        public bool StepOnTile(int tileIdx, Stage74TempleTrapNode node = null)
        {
            if (tilesSolved) return true;
            if (tileIdx == SafeTileOrder[tileStep])
            {
                tileStep++;
                node?.SetTileGlow(Palette.EmeraldSuccess);
                AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                if (tileStep >= 12)
                {
                    tilesSolved = true;
                    SaveManager.Instance?.RecordPuzzleSolved(74, "tiles");
                    if (key1Item != null) key1Item.SetRevealed(true);
                    AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("All 12 Sacred Tiles Cleared! Stone Platform Raised Key #1!", false, 3.8f);
                }
                else
                {
                    UIManager.Instance?.ShowToast($"Safe Tile #{tileIdx + 1} ({tileStep}/12)", false, 1.5f);
                }
                RefreshUi();
                return true;
            }

            tileStep = 0;
            if (tileNodes != null)
                for (int i = 0; i < tileNodes.Length; i++)
                    if (tileNodes[i] != null) tileNodes[i].SetTileGlow(Palette.MuseumSandstone);
            node?.SetTileGlow(Palette.DangerRed);
            AudioManager.Instance?.PlaySfx(SfxType.TileTrap);
            UIManager.Instance?.ShowToast("Stone Dart Trap Triggered! Retry the 12-tile serpent walk!", true, 2.5f);
            RefreshUi();
            return false;
        }

        public bool RotateStatue()
        {
            if (statueSolved) return true;
            statueAngleDeg = (statueAngleDeg + 90) % 360;
            if (rotatingStatue != null) rotatingStatue.localRotation = Quaternion.Euler(0f, statueAngleDeg, 0f);
            AudioManager.Instance?.PlaySfx(SfxType.StoneGrind);
            if (statueAngleDeg == 180)
            {
                statueSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(74, "statue");
                if (key2Item != null) key2Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Statue Shadow Matched Wall Carving (180°)! Key #2 Revealed!", false, 3.8f);
            }
            RefreshUi();
            return statueSolved;
        }

        public string GetGraduatedHint(int level)
        {
            if (!tilesSolved)
            {
                if (level == 1) return "Read the Carved Wall Tablet to follow the continuous 12-tile serpent path.";
                return $"Step on Tile #{SafeTileOrder[tileStep] + 1} next (Progress: {tileStep}/12).";
            }
            if (!statueSolved)
            {
                return level == 1 ? "Cast the rotating statue's shadow onto the wall engraving." : "Rotate the Stone Statue until facing 180°.";
            }
            return "Insert both temple keys into the Ancient Stone Vault.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = $"12-TILE WALK: {tileStep}/12 | STATUE SHADOW: {statueAngleDeg}° {(statueSolved ? "(Matched!)" : "(Match Wall)")}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage74HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(590f, 134f);
            card.GetComponent<Image>().color = new Color(0.14f, 0.11f, 0.06f, 0.92f);
            card.AddComponent<Outline>().effectColor = Palette.TempleGold;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "RotStat", new Vector2(0f, -34f), new Vector2(260f, 52f), "ROTATE STATUE (+90°)", () => RotateStatue());
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.24f, 0.19f, 0.10f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.TempleGold;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 16f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
