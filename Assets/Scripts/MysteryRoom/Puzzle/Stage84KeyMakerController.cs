using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage84KeyMakerController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage84_k1";
        public const string Key2Id = "key_stage84_k2";
        public const string Key3Id = "key_stage84_k3";
        private static readonly int[] Temps = { 400, 700, 950, 1200 }; // Target 950

        [SerializeField] private Transform[] fragments = new Transform[3];
        [SerializeField] private KeyItem key1Item;
        [SerializeField] private KeyItem key2Item;
        [SerializeField] private KeyItem key3Item;

        private readonly int[] fragAngles = { 90, 180, 270 }; // Target 0, 0, 0
        private bool shapeSolved;
        private int tempIdx;
        private bool moldSolved;
        private int hammerStep; // Tip(0) -> Blade(1) -> Bow(2)
        private bool hammerSolved;
        private TextMeshProUGUI hudTxt;

        public bool ShapeSolved => shapeSolved;
        public bool MoldSolved => moldSolved;
        public bool HammerSolved => hammerSolved;

        public void ConfigureKeyMaker(Transform[] frags, KeyItem k1, KeyItem k2, KeyItem k3)
        {
            fragments = frags;
            key1Item = k1;
            key2Item = k2;
            key3Item = k3;
            if (key1Item != null) key1Item.SetRevealed(false);
            if (key2Item != null) key2Item.SetRevealed(false);
            if (key3Item != null) key3Item.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(84))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(84, "shape")) { shapeSolved = true; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(84, "mold")) { moldSolved = true; key2Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(84, "hammer")) { hammerSolved = true; key3Item?.SetRevealed(true); }
            }
            EnsureHud();
            RefreshUi();
        }

        public void RotateFragment(int idx)
        {
            if (shapeSolved || idx < 0 || idx >= 3) return;
            fragAngles[idx] = (fragAngles[idx] + 90) % 360;
            if (fragments != null && fragments[idx] != null) fragments[idx].localRotation = Quaternion.Euler(0f, fragAngles[idx], 0f);
            AudioManager.Instance?.PlaySfx(SfxType.StoneGrind);
            if (fragAngles[0] == 0 && fragAngles[1] == 0 && fragAngles[2] == 0)
            {
                shapeSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(84, "shape");
                if (key1Item != null) key1Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Metal Key Outline Assembled! Key #1 Unlocked!", false, 3.6f);
            }
            RefreshUi();
        }

        public void StepTemperature()
        {
            if (moldSolved) return;
            tempIdx = (tempIdx + 1) % Temps.Length;
            AudioManager.Instance?.PlaySfx(SfxType.ButtonClick);
            RefreshUi();
        }

        public bool PourMoltenMold()
        {
            if (moldSolved) return true;
            if (Temps[tempIdx] != 950)
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast($"Wrong Furnace Heat ({Temps[tempIdx]}°C)! Smith Gauge specifies 950°C.", true, 2.5f);
                return false;
            }
            moldSolved = true;
            SaveManager.Instance?.RecordPuzzleSolved(84, "mold");
            if (key2Item != null) key2Item.SetRevealed(true);
            AudioManager.Instance?.PlaySfx(SfxType.WaterFill);
            UIManager.Instance?.ShowToast("950°C Cast Cooled Perfectly! Mold Opened -> Key #2!", false, 3.6f);
            RefreshUi();
            return true;
        }

        public bool HammerZone(int zoneIdx)
        {
            if (hammerSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.ForgeHammer);
            if (zoneIdx == hammerStep)
            {
                hammerStep++;
                if (hammerStep >= 3)
                {
                    hammerSolved = true;
                    SaveManager.Instance?.RecordPuzzleSolved(84, "hammer");
                    if (key3Item != null) key3Item.SetRevealed(true);
                    AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("Hand-Forged Master Key Complete! Collect Key #3!", false, 3.6f);
                }
                RefreshUi();
                return true;
            }
            hammerStep = 0;
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Warped Metal! Hammer order: Tip -> Blade -> Bow.", true, 2.4f);
            RefreshUi();
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (!shapeSolved) return "Rotate all 3 Workbench Metal Fragments until aligned at 0°.";
            if (!moldSolved) return "Set Furnace Temperature to 950°C, then Pour into Mold.";
            if (!hammerSolved) return "Hammer Anvil zones strictly in order: Tip -> Blade -> Bow.";
            return "Insert all 3 forged keys into the Heavy Iron Locker.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = $"SHAPE: {(shapeSolved ? "OK" : $"{fragAngles[0]}°/{fragAngles[1]}°/{fragAngles[2]}°")} | FURNACE: {Temps[tempIdx]}°C | ANVIL: {hammerStep}/3";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage84HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(620f, 134f);
            card.GetComponent<Image>().color = new Color(0.15f, 0.08f, 0.05f, 0.92f);
            card.AddComponent<Outline>().effectColor = Palette.FlameOrange;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "F0", new Vector2(-225f, -34f), new Vector2(100f, 52f), "FRAG 1", () => RotateFragment(0));
            MakeBtn(card.transform, "F1", new Vector2(-120f, -34f), new Vector2(100f, 52f), "FRAG 2", () => RotateFragment(1));
            MakeBtn(card.transform, "F2", new Vector2(-15f, -34f), new Vector2(100f, 52f), "FRAG 3", () => RotateFragment(2));
            MakeBtn(card.transform, "Temp", new Vector2(100f, -34f), new Vector2(115f, 52f), "TEMP +", StepTemperature);
            MakeBtn(card.transform, "Pour", new Vector2(220f, -34f), new Vector2(110f, 52f), "POUR", () => PourMoltenMold());
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.32f, 0.16f, 0.08f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.FlameOrange;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 14.5f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
