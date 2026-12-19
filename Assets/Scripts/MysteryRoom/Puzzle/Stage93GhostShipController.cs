using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage93GhostShipController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage93_k1";
        public const string Key2Id = "key_stage93_k2";
        public const string Key3Id = "key_stage93_k3";
        public const string Key4Id = "key_stage93_k4";
        private static readonly int[] NoteOrder = { 2, 0, 1 };

        [SerializeField] private Transform shipHelm;
        [SerializeField] private KeyItem key1Item, key2Item, key3Item, key4Item;

        private bool coordsSolved, helmSolved, pipesSolved, musicSolved;
        private int helmDeg; // Target 270
        private readonly int[] valves = { 0, 1, 0 }; // Target {1, 0, 1}
        private int musicStep;
        private TextMeshProUGUI hudTxt;

        public bool AllSolved => coordsSolved && helmSolved && pipesSolved && musicSolved;

        public void ConfigureGhostShip(Transform helm, KeyItem k1, KeyItem k2, KeyItem k3, KeyItem k4)
        {
            shipHelm = helm; key1Item = k1; key2Item = k2; key3Item = k3; key4Item = k4;
            key1Item?.SetRevealed(false); key2Item?.SetRevealed(false); key3Item?.SetRevealed(false); key4Item?.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(93))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(93, "coords")) { coordsSolved = true; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(93, "helm")) { helmSolved = true; helmDeg = 270; key2Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(93, "pipes")) { pipesSolved = true; key3Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(93, "music")) { musicSolved = true; musicStep = 3; key4Item?.SetRevealed(true); }
            }
            EnsureHud(); RefreshUi();
        }

        public bool PlotCoordinates()
        {
            if (coordsSolved) return true;
            coordsSolved = true; SaveManager.Instance?.RecordPuzzleSolved(93, "coords");
            key1Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
            UIManager.Instance?.ShowToast("Coordinates 42°N, 19°W Plotted -> Key #1! Steer Helm to 270° West!", false, 3.6f);
            RefreshUi(); return true;
        }

        public bool TurnHelm()
        {
            if (helmSolved) return true;
            helmDeg = (helmDeg + 90) % 360;
            if (shipHelm != null) shipHelm.localRotation = Quaternion.Euler(0f, 0f, helmDeg);
            AudioManager.Instance?.PlaySfx(SfxType.StoneGrind);
            if (helmDeg == 270)
            {
                helmSolved = true; SaveManager.Instance?.RecordPuzzleSolved(93, "helm");
                key2Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Helm Heading 270° WEST! Key #2 Unlocked!", false, 3.6f);
            }
            RefreshUi(); return helmSolved;
        }

        public void ToggleValve(int idx)
        {
            if (pipesSolved || idx < 0 || idx >= 3) return;
            valves[idx] = (valves[idx] + 1) % 2; AudioManager.Instance?.PlaySfx(SfxType.ValveTurn);
            if (valves[0] == 1 && valves[1] == 0 && valves[2] == 1)
            {
                pipesSolved = true; SaveManager.Instance?.RecordPuzzleSolved(93, "pipes");
                key3Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.WaterFill);
                UIManager.Instance?.ShowToast("Engine Room Drained (1-0-1) -> Key #3!", false, 3.6f);
            }
            RefreshUi();
        }

        public bool PlaySeaNote(int noteIdx)
        {
            if (musicSolved) return true;
            AudioManager.Instance?.PlayFrequency(330f + noteIdx * 110f, 0.22f);
            if (noteIdx == NoteOrder[musicStep])
            {
                musicStep++;
                if (musicStep >= 3)
                {
                    musicSolved = true; SaveManager.Instance?.RecordPuzzleSolved(93, "music");
                    key4Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("Sea Shanty Chime Played (3-1-2) -> Key #4!", false, 3.6f);
                }
                RefreshUi(); return true;
            }
            musicStep = 0; AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz); RefreshUi(); return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (!coordsSolved) return "Plot the Captain's Coordinates at the Navigation Table.";
            if (!helmSolved) return "Turn the Ship Steering Wheel to 270° (West).";
            if (!pipesSolved) return "Flip all 3 Engine Room Valves once from start (Target: 1-0-1).";
            if (!musicSolved) return "Play Dining Sea Notes in order: #3 -> #1 -> #2.";
            return "Insert all 4 Ghost Ship Keys into the Captain's Chest Vault.";
        }

        private void RefreshUi()
        {
            if (hudTxt != null)
                hudTxt.text = $"MAP:{(coordsSolved ? "OK" : "..")} | HELM:{helmDeg}° | VALVES:{valves[0]}-{valves[1]}-{valves[2]} | NOTES:{musicStep}/3";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>(); Transform hud = c != null ? c.transform.Find("HUDPanel") : null; if (hud == null) return;
            var card = new GameObject("Stage93HudCard", typeof(RectTransform), typeof(Image)); card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>(); rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f); rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(620f, 134f);
            card.GetComponent<Image>().color = new Color(0.05f, 0.12f, 0.16f, 0.92f); card.AddComponent<Outline>().effectColor = Palette.OceanTeal;
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI)); t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 14.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;
            MakeBtn(card.transform, "Hlm", new Vector2(-215f, -34f), new Vector2(130f, 52f), "HELM +90°", () => TurnHelm());
            for (int i = 0; i < 3; i++) { int v = i; MakeBtn(card.transform, $"EV{i}", new Vector2(-65f + i * 110f, -34f), new Vector2(100f, 52f), $"VALVE {i + 1}", () => ToggleValve(v)); }
            MakeBtn(card.transform, "SNote", new Vector2(235f, -34f), new Vector2(115f, 52f), "NOTE", () => PlaySeaNote(NoteOrder[musicStep % 3]));
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button)); g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.08f, 0.22f, 0.28f, 0.96f); g.AddComponent<Outline>().effectColor = Palette.BrassAccent; g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI)); t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 14.5f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
