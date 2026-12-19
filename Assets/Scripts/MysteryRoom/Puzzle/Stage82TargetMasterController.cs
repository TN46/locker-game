using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage82TargetMasterController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage82_k1";
        public const string Key2Id = "key_stage82_k2";
        public const string Key3Id = "key_stage82_k3";
        private static readonly int[] MathOrder = { 3, 6, 8 };

        [SerializeField] private KeyItem key1Item;
        [SerializeField] private KeyItem key2Item;
        [SerializeField] private KeyItem key3Item;

        private bool symbolSolved;
        private int mathStep;
        private bool mathSolved;
        private readonly int[] mirrorAngles = { 0, 90 }; // Target 45, 135
        private bool laserSolved;
        private TextMeshProUGUI hudTxt;

        public bool SymbolSolved => symbolSolved;
        public bool MathSolved => mathSolved;
        public bool LaserSolved => laserSolved;

        public void ConfigureTargetMaster(KeyItem k1, KeyItem k2, KeyItem k3)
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
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(82))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(82, "sym")) { symbolSolved = true; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(82, "math")) { mathSolved = true; mathStep = 3; key2Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(82, "laser")) { laserSolved = true; key3Item?.SetRevealed(true); }
            }
            EnsureHud();
            RefreshUi();
        }

        public bool ShootSymbol(int symIdx)
        {
            if (symbolSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.Gunshot);
            if (symIdx == 0)
            {
                symbolSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(82, "sym");
                if (key1Item != null) key1Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Direct Hit on STAR Target! Key #1 Released!", false, 3.6f);
                RefreshUi();
                return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Decoy Symbol Hit! Clue specifies STAR ONLY.", true, 2.2f);
            return false;
        }

        public bool ShootMathTarget(int val)
        {
            if (mathSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.Gunshot);
            if (val == MathOrder[mathStep])
            {
                mathStep++;
                if (mathStep >= 3)
                {
                    mathSolved = true;
                    SaveManager.Instance?.RecordPuzzleSolved(82, "math");
                    if (key2Item != null) key2Item.SetRevealed(true);
                    AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("Math Wave Cleared (3-6-8)! Drawer Opened -> Key #2!", false, 3.8f);
                }
                RefreshUi();
                return true;
            }
            mathStep = 0;
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Wrong Math Order! Screen: (3x1), (2+4), (9-1) -> 3, 6, 8.", true, 2.5f);
            RefreshUi();
            return false;
        }

        public void RotateMirror(int idx)
        {
            if (laserSolved || idx < 0 || idx >= 2) return;
            mirrorAngles[idx] = (mirrorAngles[idx] + 45) % 180;
            AudioManager.Instance?.PlaySfx(SfxType.MirrorRotate);
            if (mirrorAngles[0] == 45 && mirrorAngles[1] == 135)
            {
                laserSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(82, "laser");
                if (key3Item != null) key3Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.LaserHit);
                UIManager.Instance?.ShowToast("Laser Aligned! Sensor Unlocked Key #3!", false, 3.8f);
            }
            RefreshUi();
        }

        public string GetGraduatedHint(int level)
        {
            if (!symbolSolved) return "Shoot ONLY the STAR symbol target (index 0).";
            if (!mathSolved) return $"Solve screen clues and shoot targets in order: 3 -> 6 -> 8 (next: #{MathOrder[mathStep]}).";
            if (!laserSolved) return "Rotate Laser Mirrors to 45° and 135°.";
            return "Insert all 3 Target Keys into the Steel Vault's three keyholes.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = $"STAR: {(symbolSolved ? "OK" : "Pending")} | MATH: {mathStep}/3 | MIRRORS: {mirrorAngles[0]}°/{mirrorAngles[1]}°";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage82HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(620f, 134f);
            card.GetComponent<Image>().color = new Color(0.10f, 0.12f, 0.16f, 0.92f);
            card.AddComponent<Outline>().effectColor = Palette.RangeSteel;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "M0", new Vector2(-135f, -34f), new Vector2(215f, 52f), "ROTATE MIRROR 1", () => RotateMirror(0));
            MakeBtn(card.transform, "M1", new Vector2(135f, -34f), new Vector2(215f, 52f), "ROTATE MIRROR 2", () => RotateMirror(1));
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.20f, 0.25f, 0.34f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 16f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
