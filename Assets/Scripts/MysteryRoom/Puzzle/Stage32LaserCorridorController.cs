using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage32LaserCorridorController : MonoBehaviour
    {
        public const string KeycardId = "key_stage32_card";

        [SerializeField] private GameObject[] laserBankA;
        [SerializeField] private GameObject[] laserBankB;
        [SerializeField] private GameObject[] laserBankC;
        [SerializeField] private Stage32LaserSwitch[] switches = new Stage32LaserSwitch[2];
        [SerializeField] private Vector3 startCheckpoint = new Vector3(0f, 0f, -5.2f);
        [SerializeField] private Vector3 midCheckpoint = new Vector3(0f, 0f, 0f);

        private bool bankAOn = true;
        private bool bankBOn = false;
        private bool bankCOn = true;
        private Vector3 activeCheckpoint;
        private Transform playerTransform;
        private float scanTimer;
        private TextMeshProUGUI hudTxt;

        public bool BankAOn => bankAOn;
        public bool BankBOn => bankBOn;
        public bool BankCOn => bankCOn;
        public Vector3 ActiveCheckpoint => activeCheckpoint;

        public void ConfigureCorridor(GameObject[] a, GameObject[] b, GameObject[] c, Stage32LaserSwitch[] sws, Vector3 cp0, Vector3 cp1)
        {
            laserBankA = a; laserBankB = b; laserBankC = c; switches = sws;
            startCheckpoint = cp0; midCheckpoint = cp1;
            activeCheckpoint = startCheckpoint;
        }

        private void Start()
        {
            PlayerController pc = FindAnyObjectByType<PlayerController>();
            if (pc != null) playerTransform = pc.transform;
            activeCheckpoint = startCheckpoint;
            ApplyBanks();
            EnsureHud();
            RefreshHud();
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing) return;
            scanTimer += Time.deltaTime;
            if (playerTransform == null) return;

            if (playerTransform.position.z > midCheckpoint.z - 0.5f && activeCheckpoint != midCheckpoint)
            {
                activeCheckpoint = midCheckpoint;
                StageObjectiveHUD.Instance?.SetStepCompleted(0);
                UIManager.Instance?.ShowToast("Checkpoint Reached!", false, 2.0f);
            }

            // Check laser barrier intersection
            CheckBankHit(laserBankA, bankAOn);
            CheckBankHit(laserBankB, bankBOn);
            CheckBankHit(laserBankC, bankCOn);
        }

        private void CheckBankHit(GameObject[] bank, bool isOn)
        {
            if (!isOn || bank == null || playerTransform == null) return;
            for (int i = 0; i < bank.Length; i++)
            {
                if (bank[i] == null) continue;
                Vector3 p = bank[i].transform.position;
                if (Mathf.Abs(playerTransform.position.z - p.z) < 0.25f && Mathf.Abs(playerTransform.position.x - p.x) < 2.2f)
                {
                    TriggerLaserAlarmReset();
                    break;
                }
            }
        }

        public void TriggerLaserAlarmReset()
        {
            AudioManager.Instance?.PlaySfx(SfxType.AlarmSiren);
            if (playerTransform != null) playerTransform.position = activeCheckpoint;
            UIManager.Instance?.ShowToast("Laser Tripped! Returned to Checkpoint.", true, 2.2f);
        }

        public void ToggleSecuritySwitch(int idx)
        {
            if (idx == 0)
            {
                bankAOn = !bankAOn;
                bankBOn = !bankBOn; // paired activation
                AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                StageObjectiveHUD.Instance?.SetStepCompleted(0);
                UIManager.Instance?.ShowToast($"Switch 1: Bank A {(bankAOn ? "ON" : "OFF")}, Bank B {(bankBOn ? "ON" : "OFF")}", false, 2.4f);
            }
            else if (idx == 1)
            {
                bankBOn = false;
                bankCOn = !bankCOn;
                AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                StageObjectiveHUD.Instance?.SetStepCompleted(1);
                UIManager.Instance?.ShowToast($"Switch 2: Bank B OFF, Bank C {(bankCOn ? "ON" : "OFF")}", false, 2.4f);
            }
            ApplyBanks();
            RefreshHud();
        }

        private void ApplyBanks()
        {
            SetGroup(laserBankA, bankAOn);
            SetGroup(laserBankB, bankBOn);
            SetGroup(laserBankC, bankCOn);
            if (switches != null && switches.Length >= 2)
            {
                if (switches[0] != null) switches[0].SetLedColor(bankAOn ? Palette.DangerRed : Palette.EmeraldSuccess);
                if (switches[1] != null) switches[1].SetLedColor(bankCOn ? Palette.DangerRed : Palette.EmeraldSuccess);
            }
        }

        private void SetGroup(GameObject[] arr, bool active)
        {
            if (arr == null) return;
            for (int i = 0; i < arr.Length; i++) if (arr[i] != null) arr[i].SetActive(active);
        }

        public string GetNextLaserMazeHint()
        {
            if (bankAOn) return "Flip Security Switch #1 near the corridor entry to disable Laser Bank A.";
            if (bankCOn) return "Proceed to Mid-Corridor Switch #2 to disable Laser Bank C.";
            if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeycardId))
                return "All exit lasers are down — collect the Security Keycard from the far desk.";
            return "Use the Security Keycard on the Final Locker keyhole.";
        }

        private void RefreshHud()
        {
            if (hudTxt != null)
                hudTxt.text = $"LASER GRID — A:{(bankAOn ? "ON" : "OFF")} | B:{(bankBOn ? "ON" : "OFF")} | C:{(bankCOn ? "ON" : "OFF")}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("LaserMazeCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -84f); rt.sizeDelta = new Vector2(420f, 52f);
            card.GetComponent<Image>().color = new Color(0.14f, 0.04f, 0.06f, 0.88f);
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15f; hudTxt.color = Palette.IvoryText; hudTxt.alignment = TextAlignmentOptions.Center;
        }
    }
}
