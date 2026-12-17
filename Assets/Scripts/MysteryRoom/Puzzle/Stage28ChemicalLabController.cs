using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage28ChemicalLabController : MonoBehaviour
    {
        public static readonly string[] RequiredOrder = { "Sulfur", "Cobalt", "Emerald", "Violet" };
        public const string KeyId = "key_stage28_chem";

        [SerializeField] private Transform beakerLiquid;
        [SerializeField] private Renderer beakerLiquidRenderer;
        [SerializeField] private KeyItem rewardKey;

        private int stepIndex;
        private bool isSolved;
        private TextMeshProUGUI hudTxt;

        public int StepIndex => stepIndex;
        public bool IsSolved => isSolved;

        public void ConfigureChemLab(Transform liquidTransform, Renderer liquidRend, KeyItem keyItem)
        {
            beakerLiquid = liquidTransform;
            beakerLiquidRenderer = liquidRend;
            rewardKey = keyItem;
            if (rewardKey != null) rewardKey.SetRevealed(false);
            UpdateBeakerVisual(0, Palette.HoloCyan);
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi("Inspect Lab Notebook & pour 4 reagents in order.");
        }

        public void PourChemical(Stage28ChemicalBottle bottle)
        {
            if (bottle == null) return;
            PourChemicalByName(bottle.ChemicalName, bottle.LiquidColor);
        }

        public void PourChemicalByName(string chemName, Color col)
        {
            if (isSolved) return;

            if (chemName == RequiredOrder[stepIndex])
            {
                stepIndex++;
                UpdateBeakerVisual(stepIndex, col);
                AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                StageObjectiveHUD.Instance?.SetStepCompleted(0);

                if (stepIndex >= RequiredOrder.Length)
                {
                    isSolved = true;
                    UpdateBeakerVisual(4, Palette.GoldAccent);
                    if (rewardKey != null) rewardKey.SetRevealed(true);
                    StageObjectiveHUD.Instance?.SetStepCompleted(1);
                    AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                    UIManager.Instance?.ShowToast("Compound Stabilized! Key revealed by the Beaker!", false, 3.2f);
                    RefreshUi("MIXTURE COMPLETE! Collect Key!");
                }
                else
                {
                    RefreshUi($"Added {chemName} ({stepIndex}/4). Next reagent...");
                }
            }
            else
            {
                stepIndex = 0;
                UpdateBeakerVisual(0, Palette.DangerRed);
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast($"Volatile reaction from {chemName}! Beaker Reset.", true, 2.4f);
                RefreshUi("Mixture Reset! Consult Lab Notebook.");
            }
        }

        public void ResetBeaker()
        {
            if (isSolved) return;
            stepIndex = 0;
            UpdateBeakerVisual(0, Palette.HoloCyan);
            RefreshUi("Beaker Cleared: 0/4");
        }

        private void UpdateBeakerVisual(int count, Color c)
        {
            if (beakerLiquid != null)
            {
                float fill = Mathf.Clamp01(count / 4f);
                beakerLiquid.localScale = new Vector3(1f, Mathf.Max(0.05f, fill), 1f);
            }
            if (beakerLiquidRenderer != null)
            {
                Material m = Application.isPlaying ? beakerLiquidRenderer.material : beakerLiquidRenderer.sharedMaterial;
                m.color = c;
            }
        }

        public string GetNextChemHint()
        {
            if (isSolved)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeyId))
                    return "Pick up the Golden Lab Key revealed beside the mixing beaker.";
                return "Insert the Golden Lab Key into the locker keyhole.";
            }
            return $"Pour the {RequiredOrder[Mathf.Clamp(stepIndex, 0, RequiredOrder.Length - 1)]} reagent bottle next (ignore Crimson).";
        }

        private void RefreshUi(string msg)
        {
            if (hudTxt != null) hudTxt.text = $"CHEMICAL MIX ({stepIndex}/4)\n{msg}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("ChemLabCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -86f); rt.sizeDelta = new Vector2(390f, 64f);
            card.GetComponent<Image>().color = new Color(0.05f, 0.11f, 0.09f, 0.88f);
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15f; hudTxt.color = Palette.IvoryText; hudTxt.alignment = TextAlignmentOptions.Center;
        }
    }
}
