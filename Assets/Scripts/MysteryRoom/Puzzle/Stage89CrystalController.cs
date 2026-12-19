using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage89CrystalController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage89_k1";
        public const string Key2Id = "key_stage89_k2";
        public const string Key3Id = "key_stage89_k3";
        private static readonly int[] SoundOrder = { 0, 2, 1, 3 };
        private static readonly float[] NoteHz = { 523.25f, 587.33f, 659.25f, 783.99f };

        [SerializeField] private KeyItem key1Item;
        [SerializeField] private KeyItem key2Item;
        [SerializeField] private KeyItem key3Item;

        private int colorStep; // 0(Blue) -> 1(Pink) -> 2(Purple) -> 3(Green)
        private bool colorSolved;
        private readonly int[] prismAngles = { 0, 90 }; // Target: 45, 135
        private bool prismSolved;
        private int soundStep;
        private bool soundSolved;
        private TextMeshProUGUI hudTxt;

        public bool ColorSolved => colorSolved;
        public bool PrismSolved => prismSolved;
        public bool SoundSolved => soundSolved;

        public void ConfigureCrystals(KeyItem k1, KeyItem k2, KeyItem k3)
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
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(89))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(89, "color")) { colorSolved = true; colorStep = 4; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(89, "prism")) { prismSolved = true; key2Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(89, "sound")) { soundSolved = true; soundStep = 4; key3Item?.SetRevealed(true); }
            }
            EnsureHud();
            RefreshUi();
        }

        public bool TapColorCrystal(int idx)
        {
            if (colorSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.MagicChime);
            if (idx == colorStep)
            {
                colorStep++;
                if (colorStep >= 4)
                {
                    colorSolved = true;
                    SaveManager.Instance?.RecordPuzzleSolved(89, "color");
                    if (key1Item != null) key1Item.SetRevealed(true);
                    AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("Crystal Harmony (Blue-Pink-Purple-Green)! Key #1 Revealed!", false, 3.8f);
                }
                RefreshUi();
                return true;
            }
            colorStep = 0;
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Crystal Dissonance! Order: Blue -> Pink -> Purple -> Green.", true, 2.4f);
            RefreshUi();
            return false;
        }

        public void RotatePrism(int idx)
        {
            if (prismSolved || idx < 0 || idx >= 2) return;
            prismAngles[idx] = (prismAngles[idx] + 45) % 180;
            AudioManager.Instance?.PlaySfx(SfxType.MirrorRotate);
            if (prismAngles[0] == 45 && prismAngles[1] == 135)
            {
                prismSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(89, "prism");
                if (key2Item != null) key2Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.LaserHit);
                UIManager.Instance?.ShowToast("Crystal Light Beam Converged! Key #2 Released!", false, 3.6f);
            }
            RefreshUi();
        }

        public void PlayChimeClue()
        {
            AudioManager.Instance?.PlayFrequency(NoteHz[0], 0.2f);
            UIManager.Instance?.ShowToast("Chime Pattern: #1 (Low) -> #3 (High) -> #2 (Mid) -> #4 (Highest)", false, 3.4f);
        }

        public bool TapSoundCrystal(int idx)
        {
            if (soundSolved) return true;
            AudioManager.Instance?.PlayFrequency(NoteHz[Mathf.Clamp(idx, 0, 3)], 0.22f);
            if (idx == SoundOrder[soundStep])
            {
                soundStep++;
                if (soundStep >= 4)
                {
                    soundSolved = true;
                    SaveManager.Instance?.RecordPuzzleSolved(89, "sound");
                    if (key3Item != null) key3Item.SetRevealed(true);
                    AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("Crystal Chime Sequence Verified (1-3-2-4)! Key #3 Released!", false, 3.6f);
                }
                RefreshUi();
                return true;
            }
            soundStep = 0;
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Off-Key Tone! Sequence: Chime #1 -> #3 -> #2 -> #4.", true, 2.4f);
            RefreshUi();
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (!colorSolved) return "Tap Color Crystals in order: Blue (#1) -> Pink (#2) -> Purple (#3) -> Green (#4).";
            if (!prismSolved) return "Rotate Prism #1 to 45° and Prism #2 to 135°.";
            if (!soundSolved) return "Tap Musical Chime Crystals in order: #1 -> #3 -> #2 -> #4.";
            return "Insert all 3 Crystal Keys into the glowing crystal vault.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = $"COLORS: {colorStep}/4 | PRISMS: {prismAngles[0]}°/{prismAngles[1]}° | CHIMES: {soundStep}/4";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage89HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(620f, 134f);
            card.GetComponent<Image>().color = new Color(0.14f, 0.06f, 0.16f, 0.92f);
            card.AddComponent<Outline>().effectColor = Palette.CrystalMagenta;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "P0", new Vector2(-190f, -34f), new Vector2(160f, 52f), "PRISM 1 +45", () => RotatePrism(0));
            MakeBtn(card.transform, "P1", new Vector2(0f, -34f), new Vector2(160f, 52f), "PRISM 2 +45", () => RotatePrism(1));
            MakeBtn(card.transform, "Chm", new Vector2(190f, -34f), new Vector2(170f, 52f), "PLAY CHIME", PlayChimeClue);
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.24f, 0.10f, 0.28f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.CrystalMagenta;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 15.5f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
