using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage27ShadowManController : MonoBehaviour
    {
        [SerializeField] private Stage27PowerSwitch[] switches = new Stage27PowerSwitch[3];
        [SerializeField] private LockerController locker;
        [SerializeField] private Transform shadowCreature;
        [SerializeField] private Vector3[] patrolPoints;
        [SerializeField] private Vector3 checkpointPos = new Vector3(0f, 0f, -4.2f);
        [SerializeField] private Light playerFlashlight;

        private bool flashlightOn = true;
        private float battery = 100f;
        private bool isPlayerHidden;
        private int patrolIdx;
        private int switchesActivated;
        private bool isSolved;
        private bool isChasing;
        private Transform playerTransform;
        private TextMeshProUGUI hudTxt;
        private Image dangerBorder;

        public bool IsPlayerHidden => isPlayerHidden;
        public bool FlashlightOn => flashlightOn;
        public float Battery => battery;
        public int SwitchesActivated => switchesActivated;
        public bool IsSolved => isSolved;
        public bool IsChasing => isChasing;

        public void ConfigureShadowMan(Stage27PowerSwitch[] switchArr, LockerController targetLocker, Transform creature, Vector3[] patrol, Vector3 startCheckpoint, Light flashLight)
        {
            switches = switchArr;
            locker = targetLocker;
            shadowCreature = creature;
            patrolPoints = patrol;
            checkpointPos = startCheckpoint;
            playerFlashlight = flashLight;
            if (locker != null) locker.ConfigureExternalLock("Activate all 3 Emergency Breakers while evading the Shadow Creature.");
        }

        private void Start()
        {
            PlayerController pc = FindAnyObjectByType<PlayerController>();
            if (pc != null) playerTransform = pc.transform;
            EnsureHorrorHud();
            RefreshHud();
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing) return;

            if (flashlightOn && battery > 0f)
            {
                battery = Mathf.Max(0f, battery - Time.deltaTime * 2.2f);
                if (battery <= 0f) { flashlightOn = false; if (playerFlashlight != null) playerFlashlight.enabled = false; }
            }
            else if (!flashlightOn && battery < 100f)
            {
                battery = Mathf.Min(100f, battery + Time.deltaTime * 5.0f);
            }

            if (!isSolved && shadowCreature != null && playerTransform != null)
            {
                float distToPlayer = Vector3.Distance(shadowCreature.position, playerTransform.position);
                isChasing = !isPlayerHidden && distToPlayer < 5.5f;

                Vector3 target = isChasing
                    ? new Vector3(playerTransform.position.x, shadowCreature.position.y, playerTransform.position.z)
                    : (patrolPoints != null && patrolPoints.Length > 0 ? patrolPoints[patrolIdx] : shadowCreature.position);

                float speed = isChasing ? 2.0f : 1.35f;
                Vector3 nextPos = Vector3.MoveTowards(shadowCreature.position, target, speed * Time.deltaTime);
                shadowCreature.position = nextPos;
                Vector3 dir = target - shadowCreature.position;
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.01f) shadowCreature.rotation = Quaternion.LookRotation(dir);

                if (!isChasing && patrolPoints != null && patrolPoints.Length > 0 && Vector3.Distance(shadowCreature.position, target) < 0.2f)
                {
                    patrolIdx = (patrolIdx + 1) % patrolPoints.Length;
                }

                if (isChasing && distToPlayer < 1.15f)
                {
                    TriggerCaughtByShadow();
                }
            }

            RefreshHud();
        }

        public void ToggleFlashlight()
        {
            if (battery <= 1f && !flashlightOn) { UIManager.Instance?.ShowToast("Battery depleted! Wait briefly to recharge.", true); return; }
            flashlightOn = !flashlightOn;
            if (playerFlashlight != null) playerFlashlight.enabled = flashlightOn;
            AudioManager.Instance?.PlaySfx(SfxType.UiClick);
        }

        public void ToggleHideInSpot(Stage27HidingSpot spot)
        {
            isPlayerHidden = !isPlayerHidden;
            AudioManager.Instance?.PlaySfx(SfxType.UiClick);
            UIManager.Instance?.ShowToast(isPlayerHidden ? $"Hidden inside {spot.ObjectName}. Shadow Creature cannot see you." : "Emerged from hiding.", false, 2.4f);
            RefreshHud();
        }

        public void SetHiddenForTest(bool hide) => isPlayerHidden = hide;

        public void ForceCaughtForTest() => TriggerCaughtByShadow();

        private void TriggerCaughtByShadow()
        {
            AudioManager.Instance?.PlaySfx(SfxType.AlarmSiren);
            if (playerTransform != null) playerTransform.position = checkpointPos;
            if (shadowCreature != null && patrolPoints != null && patrolPoints.Length > 0)
                shadowCreature.position = patrolPoints[0];
            isChasing = false;
            UIManager.Instance?.ShowToast("Caught by Shadow Man! Returned to checkpoint.", true, 2.6f);
        }

        public void OnSwitchActivated(Stage27PowerSwitch sw)
        {
            switchesActivated++;
            AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
            StageObjectiveHUD.Instance?.SetStepCompleted(Mathf.Clamp(switchesActivated - 1, 0, 2));

            if (switchesActivated >= 3)
            {
                isSolved = true;
                if (locker != null) locker.SetExternalMechanismSolved(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("All 3 Breakers ON! Final Locker unlocked!", false, 3.2f);
            }
            else
            {
                UIManager.Instance?.ShowToast($"Breaker #{sw.SwitchIndex + 1} ON ({switchesActivated}/3)", false, 2.2f);
            }
            RefreshHud();
        }

        public string GetNextShadowManHint()
        {
            if (isSolved) return "All 3 switches are active! Approach the Final Locker and open it.";
            if (switches != null)
            {
                for (int i = 0; i < switches.Length; i++)
                    if (switches[i] != null && !switches[i].IsActivated)
                        return $"Sneak to Emergency Switch #{i + 1} (use cupboards/tables to hide when Shadow Man approaches).";
            }
            return "Activate all 3 breakers to unlock the locker.";
        }

        private void RefreshHud()
        {
            if (hudTxt != null)
            {
                string state = isPlayerHidden ? "HIDDEN" : (isChasing ? "DANGER: CHASING!" : "PATROL");
                hudTxt.text = $"BREAKERS: {switchesActivated}/3 | BATTERY: {Mathf.RoundToInt(battery)}%\nSTATUS: {state}";
            }
            if (dangerBorder != null)
            {
                dangerBorder.color = isChasing ? new Color(0.85f, 0.1f, 0.1f, 0.45f) : new Color(0f, 0f, 0f, 0f);
            }
        }

        private void EnsureHorrorHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;

            var dGo = new GameObject("HorrorDangerFrame", typeof(RectTransform), typeof(Image));
            dGo.transform.SetParent(hud, false);
            var dr = dGo.GetComponent<RectTransform>(); dr.anchorMin = Vector2.zero; dr.anchorMax = Vector2.one; dr.offsetMin = Vector2.zero; dr.offsetMax = Vector2.zero;
            dangerBorder = dGo.GetComponent<Image>(); dangerBorder.raycastTarget = false; dangerBorder.color = new Color(0f, 0f, 0f, 0f);

            var card = new GameObject("ShadowManCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -86f); rt.sizeDelta = new Vector2(400f, 64f);
            card.GetComponent<Image>().color = new Color(0.12f, 0.03f, 0.04f, 0.88f);
            var tGo = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(card.transform, false);
            var tr = tGo.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = tGo.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15f; hudTxt.color = Palette.IvoryText; hudTxt.alignment = TextAlignmentOptions.Center;

            var fBtn = new GameObject("FlashToggleBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            fBtn.transform.SetParent(hud, false);
            var fr = fBtn.GetComponent<RectTransform>(); fr.anchorMin = new Vector2(1f, 0f); fr.anchorMax = new Vector2(1f, 0f);
            fr.anchoredPosition = new Vector2(-196f, 280f); fr.sizeDelta = new Vector2(276f, 68f);
            fBtn.GetComponent<Image>().color = new Color(0.25f, 0.20f, 0.08f, 1f);
            fBtn.AddComponent<Outline>().effectColor = new Color(Palette.BrassAccent.r, Palette.BrassAccent.g, Palette.BrassAccent.b, 0.7f);
            var ft = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            ft.transform.SetParent(fBtn.transform, false);
            var ftr = ft.GetComponent<RectTransform>(); ftr.anchorMin = Vector2.zero; ftr.anchorMax = Vector2.one; ftr.offsetMin = Vector2.zero; ftr.offsetMax = Vector2.zero;
            var fl = ft.GetComponent<TextMeshProUGUI>(); fl.text = "FLASHLIGHT ON/OFF"; fl.fontSize = 19f; fl.fontStyle = FontStyles.Bold; fl.color = Palette.IvoryText; fl.alignment = TextAlignmentOptions.Center;
            fBtn.GetComponent<Button>().onClick.AddListener(ToggleFlashlight);
        }
    }
}
