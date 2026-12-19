using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage61PortraitsController : MonoBehaviour, IThreeLevelHintProvider
    {
        public static readonly string[] KeepsakeIds = { "item_stage61_p0", "item_stage61_p1", "item_stage61_p2", "item_stage61_p3", "item_stage61_p4" };
        public static readonly string[] KeepsakeNames = { "Royal Crown", "Feather Quill", "Concert Violin", "Silver Compass", "Brass Monocle" };
        public const string KeyId = "key_stage61_portrait";

        [SerializeField] private Transform secretPortraitDoor;
        [SerializeField] private KeyItem rewardKey;

        private readonly bool[] calmed = new bool[5];
        private int calmedCount;
        private bool isSolved;
        private TextMeshProUGUI hudTxt;

        public int CalmedCount => calmedCount;
        public bool IsSolved => isSolved;

        public void ConfigureGallery(Transform portraitDoor, KeyItem keyItem)
        {
            secretPortraitDoor = portraitDoor;
            rewardKey = keyItem;
            if (rewardKey != null) rewardKey.SetRevealed(false);
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public bool TryOfferToPortrait(int idx, Stage61PortraitProp portrait = null)
        {
            if (isSolved || idx < 0 || idx >= 5) return true;
            if (calmed[idx]) { UIManager.Instance?.ShowToast("This portrait is already at peace.", false); return true; }

            string reqId = KeepsakeIds[idx];
            if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(reqId))
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Collect the keepsakes hidden around the portrait gallery first!", true, 2.5f);
                return false;
            }
            if (InventoryManager.Instance.SelectedKeyId != reqId)
            {
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                UIManager.Instance?.ShowToast($"The portrait scowls! Select '{KeepsakeNames[idx]}' in Inventory!", true, 2.6f);
                return false;
            }

            InventoryManager.Instance.MarkKeyUsed(reqId);
            calmed[idx] = true;
            calmedCount++;
            portrait?.SetCalm(true);
            AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);

            if (calmedCount >= 5)
            {
                isSolved = true;
                if (secretPortraitDoor != null) secretPortraitDoor.localPosition += new Vector3(1.1f, 0f, 0f);
                if (rewardKey != null) rewardKey.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("All 5 Portraits Appeased! Portrait #3 Opened Secret Alcove!", false, 3.8f);
            }
            else
            {
                UIManager.Instance?.ShowToast($"Portrait #{idx + 1} Appeased ({calmedCount}/5)!", false, 2.2f);
            }
            RefreshUi();
            return true;
        }

        public string GetGraduatedHint(int level)
        {
            if (isSolved)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeyId))
                    return "Pick up the Gallery Key from the secret doorway behind Portrait #3.";
                return "Insert the Gallery Key into the locker keyhole.";
            }
            for (int i = 0; i < 5; i++)
            {
                if (!calmed[i])
                {
                    if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(KeepsakeIds[i]))
                        return $"Search the room for '{KeepsakeNames[i]}' and collect it.";
                    return level == 1
                        ? "Check each portrait's expression and plaque title to match the right keepsake."
                        : $"Select '{KeepsakeNames[i]}' in your Inventory and present it to Portrait #{i + 1}.";
                }
            }
            return "Collect the Gallery Key.";
        }

        private void RefreshUi()
        {
            if (hudTxt != null)
                hudTxt.text = isSolved
                    ? "GALLERY APPEASED — Collect Key behind Portrait #3!"
                    : $"LIVING PORTRAITS APPEASED: {calmedCount}/5";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage61HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -96f); rt.sizeDelta = new Vector2(560f, 76f);
            card.GetComponent<Image>().color = new Color(0.13f, 0.08f, 0.12f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.VelvetCurtain;
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 17f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;
        }
    }
}
