using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage97MazeController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage97_k1";
        public const string Key2Id = "key_stage97_k2";
        public const string Key3Id = "key_stage97_k3";
        private static readonly int[] TileOrder = { 0, 2, 1, 3 };

        [SerializeField] private Transform[] movingWalls = new Transform[2];
        [SerializeField] private KeyItem key1Item, key2Item, key3Item;

        private int gateStep, tileStep;
        private bool wallSolved, tileSolved, mirrorSolved;
        private bool gateOpen = true;
        private float wallTimer;
        private TextMeshProUGUI hudTxt;

        public bool WallSolved => wallSolved;
        public bool TileSolved => tileSolved;
        public bool MirrorSolved => mirrorSolved;

        public void ConfigureMaze(Transform[] walls, KeyItem k1, KeyItem k2, KeyItem k3)
        {
            movingWalls = walls; key1Item = k1; key2Item = k2; key3Item = k3;
            key1Item?.SetRevealed(false); key2Item?.SetRevealed(false); key3Item?.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(97))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(97, "wall")) { wallSolved = true; gateStep = 3; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(97, "tile")) { tileSolved = true; tileStep = 4; key2Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(97, "mirror")) { mirrorSolved = true; key3Item?.SetRevealed(true); }
            }
            EnsureHud(); RefreshUi();
        }

        private void Update()
        {
            wallTimer += Time.deltaTime;
            gateOpen = (wallTimer % 3.2f) < 2.0f;
            if (movingWalls != null)
            {
                float y = gateOpen ? 1.8f : 0.65f;
                for (int i = 0; i < movingWalls.Length; i++)
                    if (movingWalls[i] != null) movingWalls[i].localPosition = new Vector3(movingWalls[i].localPosition.x, y, movingWalls[i].localPosition.z);
            }
            RefreshUi();
        }

        public void ForceWallOpenForTest() { gateOpen = true; }

        public bool AdvanceMazeGate(int gateIdx)
        {
            if (wallSolved) return true;
            if (!gateOpen) { gateStep = 0; AudioManager.Instance?.PlaySfx(SfxType.StoneGrind); return false; }
            if (gateIdx == gateStep)
            {
                gateStep++; AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                if (gateStep >= 3)
                {
                    wallSolved = true; SaveManager.Instance?.RecordPuzzleSolved(97, "wall");
                    key1Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("Navigated Moving Wall Maze -> Key #1!", false, 3.6f);
                }
                RefreshUi(); return true;
            }
            return false;
        }

        public bool StepTrapTile(int tileIdx)
        {
            if (tileSolved) return true;
            if (tileIdx == TileOrder[tileStep])
            {
                tileStep++; AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                if (tileStep >= 4)
                {
                    tileSolved = true; SaveManager.Instance?.RecordPuzzleSolved(97, "tile");
                    key2Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("Pressure Tile Safe Route (1-3-2-4) -> Key #2!", false, 3.6f);
                }
                RefreshUi(); return true;
            }
            tileStep = 0; AudioManager.Instance?.PlaySfx(SfxType.TileTrap); RefreshUi(); return false;
        }

        public bool FollowMirrorRoute(int mirrorIdx)
        {
            if (mirrorSolved) return true;
            if (mirrorIdx == 2)
            {
                mirrorSolved = true; SaveManager.Instance?.RecordPuzzleSolved(97, "mirror");
                key3Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Mirror Reflection Route Discovered -> Key #3!", false, 3.6f);
                RefreshUi(); return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz); return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (!wallSolved) return "Advance through Shifting Gates 1 -> 2 -> 3 while GATE reads OPEN.";
            if (!tileSolved) return $"Step Safe Floor Tiles in order: 1 -> 3 -> 2 -> 4 (next: #{TileOrder[tileStep] + 1}).";
            if (!mirrorSolved) return "Inspect Mirror Route #3 pointing into the hidden alcove.";
            return "Insert all 3 Maze Keys into the Stone Underground Vault.";
        }

        private void RefreshUi()
        {
            if (hudTxt != null) hudTxt.text = $"GATES:{gateStep}/3 ({(gateOpen ? "OPEN" : "SHIFT")}) | TILES:{tileStep}/4 | MIRROR:{(mirrorSolved ? "Key #3" : "Search #3")}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>(); Transform hud = c != null ? c.transform.Find("HUDPanel") : null; if (hud == null) return;
            var card = new GameObject("Stage97HudCard", typeof(RectTransform), typeof(Image)); card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>(); rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f); rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(620f, 134f);
            card.GetComponent<Image>().color = new Color(0.08f, 0.14f, 0.10f, 0.92f); card.AddComponent<Outline>().effectColor = Palette.GreenhouseMoss;
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI)); t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;
            MakeBtn(card.transform, "W", new Vector2(-135f, -34f), new Vector2(215f, 52f), "PASS MAZE GATE", () => AdvanceMazeGate(gateStep));
            MakeBtn(card.transform, "T", new Vector2(135f, -34f), new Vector2(215f, 52f), "STEP NEXT TILE", () => StepTrapTile(TileOrder[tileStep % 4]));
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button)); g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.14f, 0.25f, 0.18f, 0.96f); g.AddComponent<Outline>().effectColor = Palette.BrassAccent; g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI)); t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 15.5f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
