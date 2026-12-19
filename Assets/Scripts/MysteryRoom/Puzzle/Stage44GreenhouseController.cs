using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage44GreenhouseController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string SeedId = "item_stage44_seed";
        public const string KeyId = "key_stage44_green";

        [SerializeField] private Transform plantVisual;
        [SerializeField] private KeyItem rootKey;

        private int growthStage; // 0..4: Seed -> Water -> Fertilizer -> SunLamp
        private bool isSolved;
        private TextMeshProUGUI hudTxt;

        public int GrowthStage => growthStage;
        public bool IsSolved => isSolved;

        public void ConfigureGreenhouse(Transform plantMesh, KeyItem keyItem)
        {
            plantVisual = plantMesh;
            rootKey = keyItem;
            if (rootKey != null) rootKey.SetRevealed(false);
            UpdatePlantScale();
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi("Find Shadow-Fern Seed & read the Botanist Notes.");
        }

        public bool ApplyCareStep(int stepIdx)
        {
            if (isSolved) return true;
            if (stepIdx == 0 && (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(SeedId)))
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Collect the Shadow-Fern Seed packet first!", true, 2.4f);
                return false;
            }

            if (stepIdx == growthStage)
            {
                if (stepIdx == 0) InventoryManager.Instance?.MarkKeyUsed(SeedId);
                growthStage++;
                UpdatePlantScale();
                AudioManager.Instance?.PlaySfx(stepIdx == 1 ? SfxType.WaterFlow : SfxType.KeyInsert);
                if (growthStage >= 4)
                {
                    isSolved = true;
                    if (rootKey != null) rootKey.SetRevealed(true);
                    AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                    UIManager.Instance?.ShowToast("Shadow-Fern Bloomed! Roots unearthed the Key!", false, 3.2f);
                    RefreshUi("BLOOM COMPLETE — Collect Key at Planter!");
                }
                else
                {
                    RefreshUi($"Plant Stage {growthStage}/4 Growing...");
                }
                return true;
            }

            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Wrong care sequence right now — check the Greenhouse Note!", true, 2.2f);
            return false;
        }

        private void UpdatePlantScale()
        {
            if (plantVisual == null) return;
            float s = 0.15f + growthStage * 0.30f;
            plantVisual.localScale = new Vector3(s, s * 1.15f, s);
        }

        public string GetGraduatedHint(int level)
        {
            if (isSolved)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeyId))
                    return "Collect the Key revealed beneath the glowing roots on the planter.";
                return "Insert the Greenhouse Key into the locker keyhole.";
            }
            if (level == 1) return "Read the Botanist's Journal beside the table: Shadow-Fern needs Seed, Water, Fertilizer, then Sunlight.";
            if (growthStage == 0 && (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(SeedId)))
                return "Collect the Seed Packet resting on the side bench.";
            string[] names = { "Plant Seed", "Botanical Water", "Mineral Fertilizer", "UV Sun Lamp" };
            if (level == 2) return $"Check step #{growthStage + 1} on the planter controls.";
            return $"Activate '{names[Mathf.Clamp(growthStage, 0, 3)]}' next.";
        }

        private void RefreshUi(string msg)
        {
            if (hudTxt != null) hudTxt.text = $"GREENHOUSE GROWTH ({growthStage}/4)\n{msg}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage44HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -96f); rt.sizeDelta = new Vector2(520f, 76f);
            card.GetComponent<Image>().color = new Color(0.05f, 0.13f, 0.08f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.GreenhouseMoss;
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 17f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.IvoryText; hudTxt.alignment = TextAlignmentOptions.Center;
        }
    }
}
