using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage45PostmanController : MonoBehaviour, IThreeLevelHintProvider
    {
        public static readonly string[] LetterKeyIds = { "item_stage45_l0", "item_stage45_l1", "item_stage45_l2" };
        public static readonly string[] LetterNames = { "Letter to Clara (Dock 7, 1984)", "Letter to Victor (Hilltop 3, 1991)", "Letter to Elena (Elm 5, 1978)" };
        public const string PostCode = "7359";

        [SerializeField] private PasswordLockController passwordLock;
        private bool[] delivered = new bool[3];
        private int deliveredCount;
        private bool isSolved;
        private TextMeshProUGUI hudTxt;

        public int DeliveredCount => deliveredCount;
        public bool IsSolved => isSolved;

        public void ConfigurePostOffice(PasswordLockController lockCtrl)
        {
            passwordLock = lockCtrl;
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public bool TryDeliverSelectedToMailbox(int boxIdx)
        {
            if (isSolved || boxIdx < 0 || boxIdx >= 3) return true;
            if (delivered[boxIdx]) { UIManager.Instance?.ShowToast("This mailbox already has its letter!", false); return true; }

            string reqId = LetterKeyIds[boxIdx];
            if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(reqId))
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Find and collect the letters on the sorting desk first!", true, 2.5f);
                return false;
            }

            if (InventoryManager.Instance.SelectedKeyId != reqId)
            {
                // Wrong letter selected: give deductive hint WITHOUT resetting solved boxes!
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                string clue = boxIdx switch
                {
                    0 => "Resident says: 'I live by Dock 7 (1984) — bring Clara's letter!'",
                    1 => "Resident says: 'Hilltop 3 observatory only accepts Victor's 1991 dispatch!'",
                    _ => "Resident says: 'Elm Ave 5 awaits Elena's 1978 envelope!'"
                };
                UIManager.Instance?.ShowToast(clue, true, 3.0f);
                return false;
            }

            InventoryManager.Instance.MarkKeyUsed(reqId);
            delivered[boxIdx] = true;
            deliveredCount++;
            AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);

            if (deliveredCount >= 3)
            {
                isSolved = true;
                AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                UIManager.Instance?.ShowToast($"All Mail Delivered! Secret Locker Passcode: {PostCode}", false, 4.2f);
            }
            else
            {
                UIManager.Instance?.ShowToast($"Delivered Letter #{boxIdx + 1}! ({deliveredCount}/3)", false, 2.2f);
            }
            RefreshUi();
            return true;
        }

        public string GetGraduatedHint(int level)
        {
            if (isSolved) return $"Your clue: Enter postcode {PostCode} into the Post Office locker keypad.";
            if (level == 1) return "Read the names, dates, and addresses on all 3 desk letters and match them to the mailboxes.";
            for (int i = 0; i < 3; i++)
            {
                if (!delivered[i])
                {
                    if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(LetterKeyIds[i]))
                        return $"Pick up '{LetterNames[i]}' from the sorting counter.";
                    return level == 2
                        ? $"Select '{LetterNames[i]}' in your Inventory and check Mailbox #{i + 1}."
                        : $"Select '{LetterNames[i]}' and deliver it to Mailbox #{i + 1}.";
                }
            }
            return $"Code is {PostCode}.";
        }

        private void RefreshUi()
        {
            if (hudTxt != null)
                hudTxt.text = isSolved
                    ? $"ALL MAIL SORTED — CODE: {PostCode}"
                    : $"MAIL DELIVERED: {deliveredCount}/3 — Match Letter Name & Address";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage45HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -96f); rt.sizeDelta = new Vector2(540f, 74f);
            card.GetComponent<Image>().color = new Color(0.14f, 0.10f, 0.06f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.PostOfficeTan;
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 17f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;
        }
    }
}
