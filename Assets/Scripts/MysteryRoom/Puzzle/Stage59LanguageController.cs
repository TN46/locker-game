using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage59LanguageController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string CipherCode = "8436";
        private static readonly int[] TargetOrder = { 1, 0, 2 }; // SUN(1) -> RISES(0) -> UNDER MOON(2)
        private static readonly string[] Words = { "RISES", "SUN", "UNDER MOON" };

        [SerializeField] private PasswordLockController passwordLock;
        private int step = 0;
        private bool isSolved;
        private TextMeshProUGUI hudTxt;

        public int Step => step;
        public bool IsSolved => isSolved;

        public void ConfigureLanguage(PasswordLockController lockCtrl)
        {
            passwordLock = lockCtrl;
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public bool ActivateInscription(int tabletIdx)
        {
            if (isSolved) return true;
            if (tabletIdx == TargetOrder[step])
            {
                step++;
                AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                if (step >= 3)
                {
                    isSolved = true;
                    AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                    UIManager.Instance?.ShowToast($"\"SUN RISES UNDER MOON\"! Decoded Locker PIN: {CipherCode}", false, 4.2f);
                }
                else
                {
                    UIManager.Instance?.ShowToast($"Translated: '{Words[tabletIdx]}' ({step}/3)", false, 2.2f);
                }
                RefreshUi();
                return true;
            }

            step = 0;
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Grammar Mismatch! Sequence Reset — consult the Rosetta Codex.", true, 2.5f);
            RefreshUi();
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (isSolved) return $"Your clue: Enter {CipherCode} on the library locker keypad.";
            if (level == 1) return "Inspect the Rosetta Lexicon on the desk and order the 3 stone tablets into a sensible phrase.";
            if (level == 2) return $"Next word (#{step + 1}) in the phrase 'SUN RISES UNDER MOON' is '{Words[TargetOrder[step]]}'.";
            return $"Activate Tablet '{Words[TargetOrder[step]]}' (index {TargetOrder[step]}).";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = isSolved
                ? $"PHRASE COMPLETE: \"SUN RISES UNDER MOON\" — PIN: {CipherCode}"
                : $"ANCIENT LEXICON | Translated Words: {step}/3";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage59HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -96f); rt.sizeDelta = new Vector2(600f, 76f);
            card.GetComponent<Image>().color = new Color(0.11f, 0.09f, 0.14f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.CathedralViolet;
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 16f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;
        }
    }
}
