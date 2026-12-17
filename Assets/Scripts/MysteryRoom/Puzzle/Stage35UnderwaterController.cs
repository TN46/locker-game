using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage35UnderwaterController : MonoBehaviour
    {
        public static readonly int[] RequiredValveOrder = { 1, 3, 0, 2 }; // B -> D -> A -> C
        public static readonly string[] ValveNames = { "A", "B", "C", "D" };
        public const string KeyId = "key_stage35_ocean";

        [SerializeField] private Transform compartmentDoor;
        [SerializeField] private KeyItem rewardKey;
        [SerializeField] private Vector3 checkpointPos = new Vector3(0f, 0f, -4.2f);

        private float oxygen = 100f;
        private int stepIndex;
        private bool isSolved;
        private Transform playerTransform;
        private TextMeshProUGUI hudTxt;
        private Image o2BarFill;

        public float Oxygen => oxygen;
        public int StepIndex => stepIndex;
        public bool IsSolved => isSolved;

        public void ConfigureUnderwater(Transform door, KeyItem keyItem, Vector3 startPos)
        {
            compartmentDoor = door;
            rewardKey = keyItem;
            checkpointPos = startPos;
            if (rewardKey != null) rewardKey.SetRevealed(false);
        }

        private void Start()
        {
            PlayerController pc = FindAnyObjectByType<PlayerController>();
            if (pc != null) playerTransform = pc.transform;
            EnsureHud();
            RefreshHud();
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing) return;
            oxygen = Mathf.Max(0f, oxygen - Time.deltaTime * 1.5f);
            if (oxygen <= 0f) TriggerOxygenReset();
            RefreshHud();
        }

        public void RefillOxygen()
        {
            oxygen = 100f;
            AudioManager.Instance?.PlaySfx(SfxType.WaterFlow);
            UIManager.Instance?.ShowToast("Oxygen Tank Refilled to 100%!", false, 2.2f);
            RefreshHud();
        }

        public void SetLowOxygenForTest(float o2) => oxygen = o2;

        private void TriggerOxygenReset()
        {
            oxygen = 100f;
            stepIndex = 0;
            AudioManager.Instance?.PlaySfx(SfxType.AlarmSiren);
            if (playerTransform != null) playerTransform.position = checkpointPos;
            UIManager.Instance?.ShowToast("Oxygen depleted! Emergency surfaced at O2 checkpoint.", true, 2.6f);
            RefreshHud();
        }

        public void TurnValve(Stage35OxygenPipeValve valve)
        {
            if (isSolved || valve == null) return;
            valve.transform.Rotate(0f, 0f, 90f);

            if (valve.ValveIndex == RequiredValveOrder[stepIndex])
            {
                stepIndex++;
                AudioManager.Instance?.PlaySfx(SfxType.WaterFlow);
                StageObjectiveHUD.Instance?.SetStepCompleted(0);
                if (stepIndex >= RequiredValveOrder.Length)
                {
                    isSolved = true;
                    StageObjectiveHUD.Instance?.SetStepCompleted(1);
                    if (compartmentDoor != null) compartmentDoor.localPosition += new Vector3(0.8f, 0f, 0f);
                    if (rewardKey != null) rewardKey.SetRevealed(true);
                    AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("Pressure Restored! Submerged Compartment Open — Collect Key!", false, 3.2f);
                }
                else
                {
                    UIManager.Instance?.ShowToast($"Valve {ValveNames[valve.ValveIndex]} Sealed ({stepIndex}/4)", false, 2.0f);
                }
            }
            else
            {
                stepIndex = 0;
                oxygen = Mathf.Max(15f, oxygen - 15f);
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Pressure Surge! Sequence Reset (-15% O2).", true, 2.4f);
            }
            RefreshHud();
        }

        public string GetNextUnderwaterHint()
        {
            if (isSolved)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeyId))
                    return "Pick up the Brass Submersible Key from the opened pressure compartment.";
                return "Insert the Brass Submersible Key into the locker keyhole.";
            }
            return $"Turn Pressure Valve {ValveNames[RequiredValveOrder[Mathf.Clamp(stepIndex, 0, RequiredValveOrder.Length - 1)]]} next (refill O2 at the tank anytime).";
        }

        private void RefreshHud()
        {
            if (hudTxt != null)
                hudTxt.text = $"OXYGEN: {Mathf.CeilToInt(oxygen)}% | PRESSURE STEP: {stepIndex}/4";
            if (o2BarFill != null)
            {
                o2BarFill.fillAmount = oxygen / 100f;
                o2BarFill.color = oxygen < 25f ? Palette.DangerRed : Palette.HoloCyan;
            }
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;

            var card = new GameObject("UnderwaterHudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -86f); rt.sizeDelta = new Vector2(400f, 64f);
            card.GetComponent<Image>().color = new Color(0.03f, 0.09f, 0.14f, 0.90f);

            var tGo = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(card.transform, false);
            var tr = tGo.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0, 0.42f); tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = tGo.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 14f; hudTxt.color = Palette.HoloCyan; hudTxt.alignment = TextAlignmentOptions.Center;

            var bg = new GameObject("O2Bg", typeof(RectTransform), typeof(Image));
            bg.transform.SetParent(card.transform, false);
            var br = bg.GetComponent<RectTransform>(); br.anchoredPosition = new Vector2(0f, -16f); br.sizeDelta = new Vector2(340f, 14f);
            bg.GetComponent<Image>().color = new Color(0.08f, 0.14f, 0.20f, 1f);

            var fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(bg.transform, false);
            var fr = fill.GetComponent<RectTransform>(); fr.anchorMin = Vector2.zero; fr.anchorMax = Vector2.one; fr.offsetMin = Vector2.zero; fr.offsetMax = Vector2.zero;
            o2BarFill = fill.GetComponent<Image>(); o2BarFill.type = Image.Type.Filled; o2BarFill.fillMethod = Image.FillMethod.Horizontal;
        }
    }
}
