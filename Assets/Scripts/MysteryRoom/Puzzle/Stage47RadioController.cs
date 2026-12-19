using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage47RadioController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string DecodedPasscode = "5173";
        public static readonly float[] Presets = { 76.2f, 88.5f, 94.1f, 102.3f, 118.6f, 144.0f, 160.4f };
        private static readonly int[] TargetPresetIndices = { 1, 3, 5 }; // 88.5 -> 102.3 -> 144.0

        [SerializeField] private PasswordLockController passwordLock;
        [SerializeField] private Renderer signalLamp;

        private int currentPresetIdx = 0;
        private int lockedStep = 0;
        private bool isSolved;
        private TextMeshProUGUI hudTxt;

        public int CurrentPresetIndex => currentPresetIdx;
        public int LockedStep => lockedStep;
        public bool IsSolved => isSolved;
        public float CurrentFrequency => Presets[currentPresetIdx];

        public void ConfigureRadio(PasswordLockController lockCtrl, Renderer lamp)
        {
            passwordLock = lockCtrl;
            signalLamp = lamp;
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public void StepFrequency(int delta)
        {
            if (isSolved) return;
            currentPresetIdx = (currentPresetIdx + delta + Presets.Length) % Presets.Length;
            AudioManager.Instance?.PlaySfx(SfxType.RadioStatic);
            RefreshUi();
        }

        public void SetPresetIndex(int idx)
        {
            if (isSolved) return;
            currentPresetIdx = Mathf.Clamp(idx, 0, Presets.Length - 1);
            AudioManager.Instance?.PlaySfx(SfxType.RadioStatic);
            RefreshUi();
        }

        public bool LockCurrentFrequency()
        {
            if (isSolved) return true;
            if (currentPresetIdx == TargetPresetIndices[lockedStep])
            {
                lockedStep++;
                AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                if (signalLamp != null)
                {
                    Material m = Application.isPlaying ? signalLamp.material : signalLamp.sharedMaterial;
                    m.color = lockedStep >= 3 ? Palette.EmeraldSuccess : Palette.BrassHighlight;
                }
                if (lockedStep >= 3)
                {
                    isSolved = true;
                    AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                    UIManager.Instance?.ShowToast($"Signal 100%! Decoded Broadcast: {DecodedPasscode}", false, 4.2f);
                }
                else
                {
                    UIManager.Instance?.ShowToast($"Carrier Locked ({Presets[currentPresetIdx]:0.0} MHz)! Step {lockedStep}/3", false, 2.2f);
                }
                RefreshUi();
                return true;
            }

            lockedStep = 0;
            if (signalLamp != null)
            {
                Material m = Application.isPlaying ? signalLamp.material : signalLamp.sharedMaterial;
                m.color = Palette.DangerRed;
            }
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Static Interference! Sequence Reset (0/3).", true, 2.4f);
            RefreshUi();
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (isSolved) return $"Your clue: Enter decoded transmission code {DecodedPasscode} into the locker.";
            if (level == 1) return "Read the logbook on the radio console for the 3 emergency broadcast frequencies in order.";
            float targetFreq = Presets[TargetPresetIndices[lockedStep]];
            if (level == 2) return $"Tune the dial for Carrier Step #{lockedStep + 1} (near {Mathf.FloorToInt(targetFreq)} MHz).";
            return $"Dial to {targetFreq:0.0} MHz and press LOCK SIGNAL.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = isSolved
                ? $"BROADCAST DECODED (100%) — PASSCODE: {DecodedPasscode}"
                : $"RADIO: {CurrentFrequency:0.0} MHz | SIGNAL LOCKED: {lockedStep}/3";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage47HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(560f, 134f);
            card.GetComponent<Image>().color = new Color(0.08f, 0.11f, 0.12f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.BrassAccent;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 17f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "FreqDown", new Vector2(-175f, -34f), new Vector2(150f, 54f), "< TUNE -", () => StepFrequency(-1));
            MakeBtn(card.transform, "FreqLock", new Vector2(0f, -34f), new Vector2(170f, 54f), "LOCK SIGNAL", () => LockCurrentFrequency());
            MakeBtn(card.transform, "FreqUp", new Vector2(175f, -34f), new Vector2(150f, 54f), "TUNE + >", () => StepFrequency(1));
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.16f, 0.24f, 0.30f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 16f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
