using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage70OriginBossController : MonoBehaviour, IThreeLevelHintProvider
    {
        public static readonly string[] RelicIds = { "item_stage70_r0", "item_stage70_r1", "item_stage70_r2", "item_stage70_r3" };
        public static readonly string[] RelicNames = { "Obsidian Seal", "Celestial Prism", "Chrono Gear", "Origin Crown" };

        [SerializeField] private LockerController ultimateLocker;
        [SerializeField] private KeyItem[] chamberRelics = new KeyItem[4];

        private readonly bool[] chamberCleared = new bool[4];
        private bool isOriginUnlocked;
        private TextMeshProUGUI hudTxt;

        public bool IsOriginUnlocked => isOriginUnlocked;

        public void ConfigureOrigin(LockerController locker, KeyItem[] relics)
        {
            ultimateLocker = locker;
            chamberRelics = relics;
            if (chamberRelics != null)
                for (int i = 0; i < chamberRelics.Length; i++) if (chamberRelics[i] != null) chamberRelics[i].SetRevealed(false);
            if (ultimateLocker != null) ultimateLocker.ConfigureExternalLock("Conquer all 4 Ancient Chambers and unite the 4 Origin Relics first!");
        }

        private void Awake()
        {
            if (ultimateLocker != null && !isOriginUnlocked)
                ultimateLocker.ConfigureExternalLock("Conquer all 4 Ancient Chambers and unite the 4 Origin Relics first!");
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public bool ConquerChamber(int idx)
        {
            if (isOriginUnlocked || idx < 0 || idx >= 4) return true;
            if (chamberCleared[idx]) { UIManager.Instance?.ShowToast($"Chamber #{idx + 1} Trial already completed!", false); return true; }

            chamberCleared[idx] = true;
            if (chamberRelics != null && idx < chamberRelics.Length && chamberRelics[idx] != null)
                chamberRelics[idx].SetRevealed(true);
            AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
            UIManager.Instance?.ShowToast($"Ancient Chamber #{idx + 1} Conquered! Collect '{RelicNames[idx]}'!", false, 3.0f);
            RefreshUi();
            return true;
        }

        public bool UniteOriginPedestal()
        {
            if (isOriginUnlocked) return true;
            if (InventoryManager.Instance == null) return false;
            for (int i = 0; i < 4; i++)
            {
                if (!InventoryManager.Instance.HasKey(RelicIds[i]))
                {
                    AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                    UIManager.Instance?.ShowToast($"Missing Relic '{RelicNames[i]}' from Chamber #{i + 1}!", true, 2.6f);
                    return false;
                }
            }

            for (int i = 0; i < 4; i++) InventoryManager.Instance.MarkKeyUsed(RelicIds[i]);
            isOriginUnlocked = true;
            ultimateLocker?.SetExternalMechanismSolved(true);
            AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
            UIManager.Instance?.ShowToast("ORIGIN MECHANISM AWAKENED! Open the Ultimate Locker for Victory!", false, 4.4f);
            RefreshUi();
            return true;
        }

        public string GetGraduatedHint(int level)
        {
            if (isOriginUnlocked) return "Open Stage 70 Ultimate Vault Locker to claim the Legendary Escape Badge!";
            for (int i = 0; i < 4; i++)
            {
                if (!chamberCleared[i])
                    return level == 1
                        ? "Explore all four surrounding Ancient Chambers in the Origin Hall."
                        : $"Activate Chamber Shrine #{i + 1} to reveal '{RelicNames[i]}'.";
                if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(RelicIds[i]))
                    return $"Pick up '{RelicNames[i]}' in Chamber #{i + 1}.";
            }
            return "Approach the Central Origin Pedestal to unite all 4 Relics.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            int cnt = 0;
            for (int i = 0; i < 4; i++) if (chamberCleared[i]) cnt++;
            hudTxt.text = isOriginUnlocked
                ? "ORIGIN SEAL BROKEN — OPEN ULTIMATE LOCKER!"
                : $"THE ORIGIN CHAMBER | Chambers Cleared: {cnt}/4";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage70HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -96f); rt.sizeDelta = new Vector2(600f, 76f);
            card.GetComponent<Image>().color = new Color(0.14f, 0.10f, 0.04f, 0.92f);
            card.AddComponent<Outline>().effectColor = Palette.BrassHighlight;
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 16.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;
        }
    }
}
