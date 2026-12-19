using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage68CollectorController : MonoBehaviour, IThreeLevelHintProvider
    {
        public static readonly string[] RelicIds = { "item_stage68_a0", "item_stage68_a1", "item_stage68_a2", "item_stage68_a3" };
        public static readonly string[] RelicNames = { "North Coin", "East Prism", "South Chime", "West Crest" };

        [SerializeField] private LockerController externalLocker;
        [SerializeField] private KeyItem[] alcoveRelics = new KeyItem[4];

        private int unlockedAlcoves = 0; // Sequential estate chain 0 -> 1 -> 2 -> 3
        private bool isSolved;
        private TextMeshProUGUI hudTxt;

        public int UnlockedAlcoves => unlockedAlcoves;
        public bool IsSolved => isSolved;

        public void ConfigureCollector(LockerController locker, KeyItem[] relics)
        {
            externalLocker = locker;
            alcoveRelics = relics;
            if (alcoveRelics != null)
                for (int i = 0; i < alcoveRelics.Length; i++) if (alcoveRelics[i] != null) alcoveRelics[i].SetRevealed(false);
            if (externalLocker != null) externalLocker.ConfigureExternalLock("Unlock all 4 Compass Alcoves and unite the 4 Relics on the Pedestal first!");
        }

        private void Awake()
        {
            if (externalLocker != null && !isSolved)
                externalLocker.ConfigureExternalLock("Unlock all 4 Compass Alcoves and unite the 4 Relics on the Pedestal first!");
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public bool ActivateAlcove(int idx)
        {
            if (isSolved || idx < 0 || idx >= 4) return true;
            if (idx < unlockedAlcoves) { UIManager.Instance?.ShowToast($"Alcove #{idx + 1} already unlocked!", false); return true; }
            if (idx > unlockedAlcoves)
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast($"Alcove Seal Active! Solve Alcove #{unlockedAlcoves + 1} first.", true, 2.5f);
                return false;
            }
            if (idx > 0 && (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(RelicIds[idx - 1])))
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast($"Collect '{RelicNames[idx - 1]}' from Alcove #{idx} first!", true, 2.5f);
                return false;
            }

            if (alcoveRelics != null && idx < alcoveRelics.Length && alcoveRelics[idx] != null)
                alcoveRelics[idx].SetRevealed(true);
            unlockedAlcoves++;
            AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
            UIManager.Instance?.ShowToast($"Alcove #{idx + 1} Opened! Collect '{RelicNames[idx]}'!", false, 2.8f);
            RefreshUi();
            return true;
        }

        public bool PlaceRelicsOnPedestal()
        {
            if (isSolved) return true;
            if (InventoryManager.Instance == null) return false;
            for (int i = 0; i < 4; i++)
            {
                if (!InventoryManager.Instance.HasKey(RelicIds[i]))
                {
                    AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                    UIManager.Instance?.ShowToast($"Missing Estate Relic: '{RelicNames[i]}'!", true, 2.5f);
                    return false;
                }
            }
            for (int i = 0; i < 4; i++) InventoryManager.Instance.MarkKeyUsed(RelicIds[i]);
            isSolved = true;
            externalLocker?.SetExternalMechanismSolved(true);
            AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
            UIManager.Instance?.ShowToast("All 4 Estate Relics United! Collector Vault Locker Unlocked!", false, 3.8f);
            RefreshUi();
            return true;
        }

        public string GetGraduatedHint(int level)
        {
            if (isSolved) return "All 4 Relics united — open the Collector Vault Locker.";
            for (int i = 0; i < 4; i++)
            {
                if (i >= unlockedAlcoves)
                    return level == 1
                        ? "Unlock the 4 Estate Alcoves in compass order (North -> East -> South -> West)."
                        : $"Activate Alcove #{i + 1} next.";
                if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(RelicIds[i]))
                    return $"Collect '{RelicNames[i]}' inside Alcove #{i + 1}.";
            }
            return "Approach the Central Estate Pedestal to place all 4 relics.";
        }

        private void RefreshUi()
        {
            if (hudTxt != null)
                hudTxt.text = isSolved
                    ? "ESTATE PEDESTAL COMPLETE — Locker Unlocked!"
                    : $"GRAND ESTATE ALCOVES | Unlocked: {unlockedAlcoves}/4 (North -> East -> South -> West)";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage68HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -96f); rt.sizeDelta = new Vector2(600f, 76f);
            card.GetComponent<Image>().color = new Color(0.11f, 0.09f, 0.07f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;
        }
    }
}
