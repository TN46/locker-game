using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage71DetectiveController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage71_k1";
        public const string Key2Id = "key_stage71_k2";
        public static readonly string[] LoupeZones = { "Top Left Margin", "Center Suspect Portrait", "Lamp Reflection", "Bottom Frame Corner" };
        public static readonly string[] Symbols = { "Moon", "Eye", "Key", "Crown" };

        [SerializeField] private KeyItem key1Item;
        [SerializeField] private KeyItem key2Item;
        [SerializeField] private Transform boardCompartmentDoor;

        private bool loupeKeyRevealed;
        private int clueStep; // 0=start, 1=drawer(#3), 2=book3(Moon-Eye-Key)
        private readonly int[] boardSymbols = { 0, 0, 0 }; // Target: Moon(0), Eye(1), Key(2)
        private bool key2Revealed;
        private TextMeshProUGUI hudTxt;
        private GameObject loupeModal;

        public bool LoupeKeyRevealed => loupeKeyRevealed;
        public int ClueStep => clueStep;
        public bool Key2Revealed => key2Revealed;

        public void ConfigureDetective(KeyItem k1, KeyItem k2, Transform boardDoor)
        {
            key1Item = k1;
            key2Item = k2;
            boardCompartmentDoor = boardDoor;
            if (key1Item != null) key1Item.SetRevealed(false);
            if (key2Item != null) key2Item.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(71))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(71, "loupe")) { loupeKeyRevealed = true; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(71, "clue1")) clueStep = Mathf.Max(clueStep, 1);
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(71, "clue2")) clueStep = Mathf.Max(clueStep, 2);
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(71, "board")) { key2Revealed = true; key2Item?.SetRevealed(true); }
            }
            EnsureHud();
            RefreshUi();
        }

        public void OpenPhotoLoupe()
        {
            if (loupeModal != null) loupeModal.SetActive(true);
            AudioManager.Instance?.PlaySfx(SfxType.Inspect);
            UIManager.Instance?.ShowToast("Slide the Magnifying Glass across the 4 zones of the suspicious photo!", false, 2.8f);
        }

        public bool ScanPhotoZone(int zoneIdx)
        {
            if (loupeKeyRevealed) return true;
            AudioManager.Instance?.PlaySfx(SfxType.UiClick);
            if (zoneIdx == 3)
            {
                loupeKeyRevealed = true;
                if (key1Item != null) key1Item.SetRevealed(true);
                SaveManager.Instance?.RecordPuzzleSolved(71, "loupe");
                if (loupeModal != null) loupeModal.SetActive(false);
                AudioManager.Instance?.PlaySfx(SfxType.PickupKey);
                UIManager.Instance?.ShowToast("Magnifier Discovered Key #1 tucked inside the photo corner!", false, 3.6f);
                RefreshUi();
                return true;
            }
            UIManager.Instance?.ShowToast($"Zoom ({LoupeZones[Mathf.Clamp(zoneIdx, 0, 3)]}): Smudged ink — inspect another corner.", false, 2.0f);
            return false;
        }

        public void OpenDeskDrawer()
        {
            if (clueStep < 1)
            {
                clueStep = 1;
                SaveManager.Instance?.RecordPuzzleSolved(71, "clue1");
            }
            AudioManager.Instance?.PlaySfx(SfxType.SlideDoor);
            UIManager.Instance?.ShowToast("Drawer Slip #1: 'Cross-reference Case Book #3 on the bookshelf!'", false, 3.6f);
            RefreshUi();
        }

        public bool InspectBook(int bookNum)
        {
            if (clueStep < 1)
            {
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                UIManager.Instance?.ShowToast("Search the locked desk drawer first to learn which case file book matters.", true, 2.4f);
                return false;
            }
            AudioManager.Instance?.PlaySfx(SfxType.BookInspect);
            if (bookNum == 3)
            {
                if (clueStep < 2) { clueStep = 2; SaveManager.Instance?.RecordPuzzleSolved(71, "clue2"); }
                UIManager.Instance?.ShowToast("Book #3 Page: Unusual Symbols etched — MOON -> EYE -> KEY!", false, 3.8f);
                RefreshUi();
                return true;
            }
            UIManager.Instance?.ShowToast($"Book #{bookNum}: Unrelated cold case ledger.", false, 2.0f);
            return false;
        }

        public bool CycleBoardSymbol(int slot)
        {
            if (key2Revealed || slot < 0 || slot >= 3) return true;
            if (clueStep < 2)
            {
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                UIManager.Instance?.ShowToast("Decode Case Book #3 first to discover the board symbol cipher!", true, 2.4f);
                return false;
            }
            boardSymbols[slot] = (boardSymbols[slot] + 1) % Symbols.Length;
            AudioManager.Instance?.PlaySfx(SfxType.ButtonClick);
            return VerifyBoardSymbols();
        }

        public bool SetBoardSymbols(int s0, int s1, int s2)
        {
            if (key2Revealed) return true;
            if (clueStep < 2) return false;
            boardSymbols[0] = s0; boardSymbols[1] = s1; boardSymbols[2] = s2;
            return VerifyBoardSymbols();
        }

        private bool VerifyBoardSymbols()
        {
            RefreshUi();
            if (boardSymbols[0] == 0 && boardSymbols[1] == 1 && boardSymbols[2] == 2)
            {
                key2Revealed = true;
                SaveManager.Instance?.RecordPuzzleSolved(71, "board");
                if (boardCompartmentDoor != null) boardCompartmentDoor.localPosition += new Vector3(0.95f, 0f, 0f);
                if (key2Item != null) key2Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Investigation Board Vault Opened! Collect Key #2!", false, 3.8f);
                RefreshUi();
                return true;
            }
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (!loupeKeyRevealed)
            {
                if (level == 1) return "Use the magnifying glass on the desk to inspect the framed photograph closely.";
                if (level == 2) return "Open Photo Loupe Inspection and scan every corner of the photograph.";
                return "Scan 'Bottom Frame Corner' inside the Photo Loupe view to reveal Key #1.";
            }
            if (!key2Revealed)
            {
                if (clueStep == 0) return level == 1 ? "Check inside the desk drawer for a case reference." : "Search the Desk Drawer to reveal Book #3.";
                if (clueStep == 1) return level == 1 ? "Check the bookshelf using the case number from the drawer." : "Inspect Case Book #3 on the bookshelf.";
                return level == 2 ? "Align the 3 Investigation Board symbols matching Book #3." : "Set the Investigation Board locks to MOON -> EYE -> KEY.";
            }
            return "Insert both collected keys into the two brass keyholes on the Antique Safe.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = $"CASE: Loupe Key {(loupeKeyRevealed ? "Found" : "Hidden")} | Chain {clueStep}/2\nBoard: [{Symbols[boardSymbols[0]]} - {Symbols[boardSymbols[1]]} - {Symbols[boardSymbols[2]]}]";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = MakeCard(hud, "Stage71HudCard", new Vector2(0f, -104f), new Vector2(620f, 136f), Palette.DetectiveAmber);
            hudTxt = AddTxt(card.transform, "", 15.5f, new Vector2(0f, 0.48f), Vector2.one);
            MakeBtn(card.transform, "LoupeBtn", new Vector2(-210f, -34f), new Vector2(142f, 52f), "PHOTO LOUPE", OpenPhotoLoupe);
            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                MakeBtn(card.transform, $"Sym{i}", new Vector2(-50f + i * 115f, -34f), new Vector2(106f, 52f), $"PIN {i + 1}", () => CycleBoardSymbol(idx));
            }

            // Close-up Photo Magnifier Modal
            loupeModal = MakeCard(c.transform, "Stage71LoupeModal", Vector2.zero, new Vector2(640f, 420f), Palette.DetectiveAmber);
            var lrt = loupeModal.GetComponent<RectTransform>();
            lrt.anchorMin = new Vector2(0.5f, 0.5f); lrt.anchorMax = new Vector2(0.5f, 0.5f);
            AddTxt(loupeModal.transform, "SUSPICIOUS PHOTO — TAP LOUPE ZONES", 21f, new Vector2(0.05f, 0.78f), new Vector2(0.95f, 0.95f));
            for (int z = 0; z < 4; z++)
            {
                int zi = z;
                float bx = (z % 2 == 0) ? -145f : 145f;
                float by = (z < 2) ? 48f : -48f;
                MakeBtn(loupeModal.transform, $"Zone{z}", new Vector2(bx, by), new Vector2(260f, 74f), LoupeZones[z], () => ScanPhotoZone(zi));
            }
            MakeBtn(loupeModal.transform, "CloseLoupe", new Vector2(0f, -150f), new Vector2(210f, 56f), "CLOSE", () => loupeModal.SetActive(false));
            loupeModal.SetActive(false);
        }

        private GameObject MakeCard(Transform p, string n, Vector2 pos, Vector2 sz, Color border)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.11f, 0.08f, 0.05f, 0.94f);
            g.AddComponent<Outline>().effectColor = border;
            return g;
        }

        private TextMeshProUGUI AddTxt(Transform p, string txt, float fs, Vector2 amin, Vector2 amax)
        {
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(p, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = amin; tr.anchorMax = amax; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            var tmp = t.GetComponent<TextMeshProUGUI>(); tmp.text = txt; tmp.fontSize = fs; tmp.fontStyle = FontStyles.Bold; tmp.color = Palette.BrassHighlight; tmp.alignment = TextAlignmentOptions.Center;
            return tmp;
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.24f, 0.17f, 0.10f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            AddTxt(g.transform, lbl, 15.5f, Vector2.zero, Vector2.one).color = Color.white;
        }
    }
}
