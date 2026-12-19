using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage41MuseumController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string KeyId = "key_stage41_museum";

        [SerializeField] private Stage41MuseumArtifact[] artifacts = new Stage41MuseumArtifact[5];
        [SerializeField] private Transform cabinetDoor;
        [SerializeField] private KeyItem rewardKey;

        private int placedStep;
        private bool isSolved;
        private TextMeshProUGUI hudTxt;

        public int PlacedStep => placedStep;
        public bool IsSolved => isSolved;

        public void ConfigureMuseum(Stage41MuseumArtifact[] items, Transform door, KeyItem keyItem)
        {
            artifacts = items;
            cabinetDoor = door;
            rewardKey = keyItem;
            if (rewardKey != null) rewardKey.SetRevealed(false);
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi("Inspect all 5 artifacts, then place oldest -> newest.");
        }

        public bool SelectArtifactForTimeline(Stage41MuseumArtifact item)
        {
            if (isSolved || item == null) return true;

            if (item.ChronoIndex == placedStep)
            {
                item.SetDisplayLight(Palette.EmeraldSuccess);
                placedStep++;
                AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                if (placedStep >= 5)
                {
                    isSolved = true;
                    if (cabinetDoor != null) cabinetDoor.localPosition += new Vector3(0.8f, 0f, 0f);
                    if (rewardKey != null) rewardKey.SetRevealed(true);
                    AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("Chronology Verified! Museum Cabinet unlocked!", false, 3.2f);
                    RefreshUi("TIMELINE COMPLETE — Collect Cabinet Key!");
                }
                else
                {
                    UIManager.Instance?.ShowToast($"Recorded: {item.ObjectName} ({placedStep}/5)", false, 2.0f);
                    RefreshUi($"Exhibit #{placedStep}/5 locked — choose next era.");
                }
                return true;
            }

            item.SetDisplayLight(Palette.DangerRed);
            placedStep = 0;
            if (artifacts != null)
                for (int i = 0; i < artifacts.Length; i++)
                    if (artifacts[i] != null && artifacts[i] != item) artifacts[i].SetDisplayLight(Palette.BrassAccent);

            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Wrong Historical Order! Display lights reset.", true, 2.4f);
            RefreshUi("Reset! Inspect era dates on all 5 plaques.");
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (isSolved)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeyId))
                    return "Collect the Golden Museum Key from the opened display cabinet.";
                return "Insert the Golden Museum Key into the locker keyhole.";
            }
            if (level == 1) return "Read the era dates on every exhibit plaque and arrange them from earliest BCE to latest CE.";
            if (level == 2) return $"Look at exhibit #{placedStep + 1} in chronological order (Bronze Dagger -> Marble Bust -> Roman Coin -> Crown -> Sextant).";
            return artifacts != null && placedStep < artifacts.Length && artifacts[placedStep] != null
                ? $"Interact with '{artifacts[placedStep].ObjectName}' next."
                : "Place the oldest remaining artifact.";
        }

        private void RefreshUi(string msg)
        {
            if (hudTxt != null) hudTxt.text = $"MUSEUM CHRONOLOGY ({placedStep}/5)\n{msg}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage41HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -96f); rt.sizeDelta = new Vector2(520f, 76f);
            card.GetComponent<Image>().color = new Color(0.11f, 0.09f, 0.06f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.MuseumSandstone;
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 17f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;
        }
    }
}
