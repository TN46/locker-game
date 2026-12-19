using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage90PrisonController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage90_k1";
        public const string Key2Id = "key_stage90_k2";
        public const string Key3Id = "key_stage90_k3";
        public const string DrawerCode = "9042";

        [SerializeField] private KeyItem key1Item;
        [SerializeField] private KeyItem key2Item;
        [SerializeField] private KeyItem key3Item;

        private bool blindSpotSolved;
        private bool drawerSolved;
        private int laserStep; // Steps 0 -> 1 -> 2 across laser grid
        private bool laserSolved;
        private bool safeWindow = true;
        private float laserTimer;
        private TextMeshProUGUI hudTxt;

        public bool BlindSpotSolved => blindSpotSolved;
        public bool DrawerSolved => drawerSolved;
        public bool LaserSolved => laserSolved;

        public void ConfigurePrison(KeyItem k1, KeyItem k2, KeyItem k3)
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
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(90))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(90, "cctv")) { blindSpotSolved = true; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(90, "drawer")) { drawerSolved = true; key2Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(90, "laser")) { laserSolved = true; laserStep = 3; key3Item?.SetRevealed(true); }
            }
            EnsureHud();
            RefreshUi();
        }

        private void Update()
        {
            laserTimer += Time.deltaTime;
            safeWindow = (laserTimer % 3.0f) < 1.8f;
            RefreshUi();
        }

        public void ForceSafeLaserForTest() { safeWindow = true; }

        public bool InspectCamera(int camIdx)
        {
            if (blindSpotSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.SecurityBeep);
            if (camIdx == 1)
            {
                blindSpotSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(90, "cctv");
                if (key1Item != null) key1Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("CCTV #2 Offline Blind Spot Discovered! Key #1 Revealed!", false, 3.8f);
                RefreshUi();
                return true;
            }
            UIManager.Instance?.ShowToast($"CCTV #{camIdx + 1}: Active Sweep. Connected Clue Part = {(camIdx == 0 ? "90__" : "__42")}", false, 2.8f);
            return false;
        }

        public bool UnlockSecurityDrawer(string code)
        {
            if (drawerSolved) return true;
            if (code == DrawerCode)
            {
                drawerSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(90, "drawer");
                if (key2Item != null) key2Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Security Drawer PIN (9042) Accepted -> Key #2!", false, 3.6f);
                RefreshUi();
                return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            return false;
        }

        public bool AdvanceLaserCorridor(int step)
        {
            if (laserSolved) return true;
            if (!safeWindow)
            {
                laserStep = 0;
                AudioManager.Instance?.PlaySfx(SfxType.AlarmSiren);
                UIManager.Instance?.ShowToast("Laser Tripped! Wait for CLEAR WINDOW on HUD.", true, 2.2f);
                RefreshUi();
                return false;
            }
            if (step == laserStep)
            {
                laserStep++;
                AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                if (laserStep >= 3)
                {
                    laserSolved = true;
                    SaveManager.Instance?.RecordPuzzleSolved(90, "laser");
                    if (key3Item != null) key3Item.SetRevealed(true);
                    AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("Cleared Moving Laser Maze! Key #3 Seized!", false, 3.8f);
                }
                RefreshUi();
                return true;
            }
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (!blindSpotSolved) return "Inspect CCTV Monitor #2 to locate the Security Blind Spot.";
            if (!drawerSolved) return "Combine CCTV #1 ('90__') + CCTV #3 ('__42') -> Unlock Drawer (9042).";
            if (!laserSolved) return "Cross Laser Steps 1 -> 2 -> 3 while LASER GRID reads CLEAR.";
            return "Insert all 3 Prison Keys into the Steel Vault's three electronic keyholes.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = $"CCTV: {(blindSpotSolved ? "Key #1" : "Inspect #2")} | DRAWER: {(drawerSolved ? "Key #2" : "9042")} | LASER: {(laserSolved ? "Key #3" : $"{laserStep}/3 ({(safeWindow ? "CLEAR" : "ARMED!")})")}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage90HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(620f, 134f);
            card.GetComponent<Image>().color = new Color(0.10f, 0.12f, 0.15f, 0.92f);
            card.AddComponent<Outline>().effectColor = Palette.CrimsonAlert;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "Drw", new Vector2(-135f, -34f), new Vector2(215f, 52f), "UNLOCK DRAWER (9042)", () => UnlockSecurityDrawer(DrawerCode));
            MakeBtn(card.transform, "Laz", new Vector2(135f, -34f), new Vector2(215f, 52f), "STEP LASER MAZE", () => AdvanceLaserCorridor(laserStep));
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.24f, 0.16f, 0.18f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.CrimsonAlert;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 15f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
