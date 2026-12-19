using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage62CinemaController : MonoBehaviour, IThreeLevelHintProvider
    {
        public static readonly string[] ReelIds = { "item_stage62_reel0", "item_stage62_reel1", "item_stage62_reel2", "item_stage62_reel3" };
        public static readonly string[] ReelTitles = { "Act I: Dawn Station", "Act II: Express Train", "Act III: Bank Heist", "Act IV: Midnight Vault" };
        public const string CinemaCode = "8147";

        [SerializeField] private PasswordLockController passwordLock;
        [SerializeField] private TextMeshPro screenDisplay;

        private int loadedStep = 0; // Must load Acts I -> II -> III -> IV (0 -> 1 -> 2 -> 3)
        private bool isProjected;
        private TextMeshProUGUI hudTxt;

        public int LoadedStep => loadedStep;
        public bool IsProjected => isProjected;

        public void ConfigureCinema(PasswordLockController lockCtrl, TextMeshPro screenTxt)
        {
            passwordLock = lockCtrl;
            screenDisplay = screenTxt;
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public bool LoadNextReel(int actIndex)
        {
            if (isProjected) return true;
            if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(ReelIds[actIndex]))
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast($"Collect '{ReelTitles[actIndex]}' around the cinema first!", true, 2.5f);
                return false;
            }
            if (actIndex == loadedStep)
            {
                InventoryManager.Instance.MarkKeyUsed(ReelIds[actIndex]);
                loadedStep++;
                AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                UIManager.Instance?.ShowToast($"Loaded {ReelTitles[actIndex]} ({loadedStep}/4)!", false, 2.2f);
                if (loadedStep >= 4) TryProjectFilm();
                RefreshUi();
                return true;
            }

            AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
            UIManager.Instance?.ShowToast($"Out of Chronology! Projector needs Act {loadedStep + 1} next.", true, 2.5f);
            return false;
        }

        public bool TryProjectFilm()
        {
            if (isProjected) return true;
            if (loadedStep < 4)
            {
                // Auto-check inventory if player clicked Projector after collecting reels
                if (InventoryManager.Instance != null && InventoryManager.Instance.HasKey(ReelIds[loadedStep]))
                {
                    return LoadNextReel(loadedStep);
                }
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast($"Load all 4 Film Reels in Story Order I -> IV first ({loadedStep}/4).", true, 2.6f);
                return false;
            }

            isProjected = true;
            if (screenDisplay != null) screenDisplay.text = $"THE HIDDEN REEL\nCODE: {CinemaCode}";
            AudioManager.Instance?.PlaySfx(SfxType.ProjectorWhir);
            UIManager.Instance?.ShowToast($"Film Playing! Screen reveals Locker Code: {CinemaCode}!", false, 4.2f);
            RefreshUi();
            return true;
        }

        public string GetGraduatedHint(int level)
        {
            if (isProjected) return $"Your clue: Enter projected film code {CinemaCode} into the cinema locker.";
            if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(ReelIds[loadedStep]))
                return $"Search the cinema seats & lobby to collect '{ReelTitles[loadedStep]}'.";
            if (level == 1) return "Arrange the story reels in chronological narrative order (Act I -> Act IV) at the projector.";
            return $"Interact with the Film Projector to splice '{ReelTitles[loadedStep]}' ({loadedStep + 1}/4).";
        }

        private void RefreshUi()
        {
            if (hudTxt != null)
                hudTxt.text = isProjected
                    ? $"SILENT FILM PROJECTED — SECRET CODE: {CinemaCode}"
                    : $"CINEMA PROJECTOR | Spliced Reels: {loadedStep}/4 (I -> IV)";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage62HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(580f, 134f);
            card.GetComponent<Image>().color = new Color(0.11f, 0.09f, 0.07f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.CinemaSepia;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 16.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                MakeBtn(card.transform, $"Act{i}", new Vector2(-195f + i * 130f, -34f), new Vector2(118f, 52f), $"ACT {i + 1}", () => LoadNextReel(idx));
            }
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.22f, 0.19f, 0.16f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 16f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
