using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage49GalleryController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string SafeCode = "4920";
        public const int AuthenticIndex = 3; // Painting #4 (0-based 3)

        [SerializeField] private PasswordLockController passwordLock;
        [SerializeField] private Transform authenticFrameTransform;

        private int inspectedIndex = -1;
        private bool isSolved;
        private TextMeshProUGUI hudTxt;
        private Button certifyBtn;

        public int InspectedIndex => inspectedIndex;
        public bool IsSolved => isSolved;

        public void ConfigureGallery(PasswordLockController lockCtrl, Transform frame4)
        {
            passwordLock = lockCtrl;
            authenticFrameTransform = frame4;
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi("Inspect all 5 paintings closely with your Magnifying Loupe.");
        }

        public void InspectPainting(Stage49PaintingItem item)
        {
            if (item == null) return;
            inspectedIndex = item.PaintingIndex;
            AudioManager.Instance?.PlaySfx(SfxType.ButtonClick);
            UIManager.Instance?.ShowToast(item.LoupeDetails, false, 3.8f);
            RefreshUi($"LOUPE VIEW #{inspectedIndex + 1}: {item.LoupeDetails}");
        }

        public bool CertifyPainting(int idx)
        {
            if (isSolved) return true;
            if (idx == AuthenticIndex)
            {
                isSolved = true;
                if (authenticFrameTransform != null) authenticFrameTransform.localPosition += new Vector3(1.1f, 0f, 0f);
                if (passwordLock != null) passwordLock.SetKeypadEnabled(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast($"Original Masterpiece Found! Safe Code Revealed: {SafeCode}", false, 4.2f);
                RefreshUi($"AUTHENTIC PAINTING #4! SAFE CODE: {SafeCode}");
                return true;
            }

            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast($"Painting #{idx + 1} is a Forgery! Check signature & brushstroke clues.", true, 2.8f);
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (isSolved) return $"Your clue: Enter {SafeCode} on the gallery safe keypad.";
            if (level == 1) return "Read the Curator's Authentication Dossier on the table to compare signature dates and brushwork.";
            if (level == 2) return "One painting bears 'V. Moreau — Oak #4 (1892)' in authentic impasto gold leaf.";
            return "Inspect Painting #4 and press CERTIFY ORIGINAL.";
        }

        private void RefreshUi(string msg)
        {
            if (hudTxt != null) hudTxt.text = msg;
            if (certifyBtn != null) certifyBtn.interactable = !isSolved && inspectedIndex >= 0;
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage49HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(580f, 134f);
            card.GetComponent<Image>().color = new Color(0.11f, 0.08f, 0.07f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.BrassAccent;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            var g = new GameObject("CertifyBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(card.transform, false);
            var brt = g.GetComponent<RectTransform>(); brt.anchoredPosition = new Vector2(0f, -34f); brt.sizeDelta = new Vector2(260f, 54f);
            g.GetComponent<Image>().color = new Color(0.18f, 0.36f, 0.24f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassHighlight;
            certifyBtn = g.GetComponent<Button>();
            certifyBtn.onClick.AddListener(() => { if (inspectedIndex >= 0) CertifyPainting(inspectedIndex); });
            var lt = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            lt.transform.SetParent(g.transform, false);
            var ltr = lt.GetComponent<RectTransform>(); ltr.anchorMin = Vector2.zero; ltr.anchorMax = Vector2.one; ltr.offsetMin = Vector2.zero; ltr.offsetMax = Vector2.zero;
            var tx = lt.GetComponent<TextMeshProUGUI>(); tx.text = "CERTIFY ORIGINAL"; tx.fontSize = 17f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
