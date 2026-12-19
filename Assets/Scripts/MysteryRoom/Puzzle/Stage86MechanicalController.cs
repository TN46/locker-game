using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage86MechanicalController : MonoBehaviour, IThreeLevelHintProvider
    {
        public static readonly string[] MissingGearIds = { "item_stage86_g0", "item_stage86_g1" };
        public const string Key1Id = "key_stage86_k1";
        public const string Key2Id = "key_stage86_k2";
        public const string Key3Id = "key_stage86_k3";

        [SerializeField] private GameObject[] gearVisuals = new GameObject[2];
        [SerializeField] private KeyItem key1Item;
        [SerializeField] private KeyItem key2Item;
        [SerializeField] private KeyItem key3Item;

        private readonly bool[] gearsInstalled = new bool[2];
        private bool gearSolved;
        private int sortStep; // Item 0 -> Steel Bin (0), Item 1 -> Hazard Bin (1)
        private bool sortSolved;
        private int leverStep; // Pull 0 -> 1 -> 2
        private bool leverSolved;
        private TextMeshProUGUI hudTxt;

        public bool GearSolved => gearSolved;
        public bool SortSolved => sortSolved;
        public bool LeverSolved => leverSolved;

        public void ConfigureMechanical(GameObject[] visuals, KeyItem k1, KeyItem k2, KeyItem k3)
        {
            gearVisuals = visuals;
            key1Item = k1;
            key2Item = k2;
            key3Item = k3;
            if (gearVisuals != null)
                for (int i = 0; i < gearVisuals.Length; i++) if (gearVisuals[i] != null) gearVisuals[i].SetActive(false);
            if (key1Item != null) key1Item.SetRevealed(false);
            if (key2Item != null) key2Item.SetRevealed(false);
            if (key3Item != null) key3Item.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(86))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(86, "gear")) { gearSolved = true; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(86, "sort")) { sortSolved = true; key2Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(86, "lever")) { leverSolved = true; key3Item?.SetRevealed(true); }
            }
            EnsureHud();
            RefreshUi();
        }

        private void Update()
        {
            if (!gearSolved || gearVisuals == null) return;
            for (int i = 0; i < gearVisuals.Length; i++)
                if (gearVisuals[i] != null) gearVisuals[i].transform.Rotate(0f, 0f, (i == 0 ? 48f : -64f) * Time.deltaTime);
        }

        public bool InstallGear(int idx)
        {
            if (gearSolved || idx < 0 || idx >= 2) return true;
            if (gearsInstalled[idx]) return true;
            if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(MissingGearIds[idx]))
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast($"Find Missing Gear #{idx + 1} in the machine room first!", true, 2.4f);
                return false;
            }
            InventoryManager.Instance.MarkKeyUsed(MissingGearIds[idx]);
            gearsInstalled[idx] = true;
            if (gearVisuals != null && idx < gearVisuals.Length && gearVisuals[idx] != null) gearVisuals[idx].SetActive(true);
            AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
            if (gearsInstalled[0] && gearsInstalled[1])
            {
                gearSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(86, "gear");
                if (key1Item != null) key1Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Giant Gear Train Engaged! Key #1 Released!", false, 3.6f);
            }
            RefreshUi();
            return true;
        }

        public bool SortConveyorItem(int binIdx)
        {
            if (sortSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.ConveyorHum);
            if (binIdx == sortStep)
            {
                sortStep++;
                if (sortStep >= 2)
                {
                    sortSolved = true;
                    SaveManager.Instance?.RecordPuzzleSolved(86, "sort");
                    if (key2Item != null) key2Item.SetRevealed(true);
                    AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("All Crates Sorted! Conveyor Chute Dropped Key #2!", false, 3.6f);
                }
                else
                {
                    UIManager.Instance?.ShowToast("Steel Gear Sorted -> Bin #1! Now route Oil Drum -> Hazard Bin #2.", false, 2.5f);
                }
                RefreshUi();
                return true;
            }
            sortStep = 0;
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Mis-sorted Cargo! Route Bin #1 (Steel) then Bin #2 (Hazard).", true, 2.4f);
            RefreshUi();
            return false;
        }

        public bool PullTimedLever(int leverIdx)
        {
            if (leverSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.CraneMove);
            if (leverIdx == leverStep)
            {
                leverStep++;
                if (leverStep >= 3)
                {
                    leverSolved = true;
                    SaveManager.Instance?.RecordPuzzleSolved(86, "lever");
                    if (key3Item != null) key3Item.SetRevealed(true);
                    AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("Industrial Lever Timing Locked! Key #3 Released!", false, 3.6f);
                }
                RefreshUi();
                return true;
            }
            leverStep = 0;
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Piston Misfire! Pull Industrial Levers in order: #1 -> #2 -> #3.", true, 2.4f);
            RefreshUi();
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (!gearSolved) return "Collect both Missing Gears and mount them on Sockets #1 and #2.";
            if (!sortSolved) return "Sort Conveyor Cargo: route to Bin #1 (Steel) first, then Bin #2 (Hazard).";
            if (!leverSolved) return $"Pull Industrial Lever #{leverStep + 1} next (Order: 1 -> 2 -> 3).";
            return "Insert all 3 Industrial Keys into the Mechanical Vault.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = $"GEARS: {(gearSolved ? "Running" : $"{(gearsInstalled[0] ? 1 : 0) + (gearsInstalled[1] ? 1 : 0)}/2")} | SORT: {sortStep}/2 | LEVERS: {leverStep}/3";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage86HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(620f, 134f);
            card.GetComponent<Image>().color = new Color(0.11f, 0.11f, 0.12f, 0.92f);
            card.AddComponent<Outline>().effectColor = Palette.BrassAccent;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "B0", new Vector2(-135f, -34f), new Vector2(215f, 52f), "SORT -> STEEL BIN #1", () => SortConveyorItem(0));
            MakeBtn(card.transform, "B1", new Vector2(135f, -34f), new Vector2(215f, 52f), "SORT -> HAZARD BIN #2", () => SortConveyorItem(1));
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.22f, 0.22f, 0.24f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 15f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
