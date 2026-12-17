using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage29TrainController : MonoBehaviour
    {
        public const string LuggageCode = "529";
        public const string BrakeKeyId = "key_stage29_brake";

        [SerializeField] private KeyItem trainKey;
        [SerializeField] private Transform compartmentDoor;
        [SerializeField] private LockerController locker;
        [SerializeField] private Transform cabinRoot;

        private float arrivalSeconds = 240f;
        private bool luggageOpened;
        private bool trainStopped;
        private GameObject luggageModal;
        private TMP_InputField codeInput;
        private TextMeshProUGUI hudTimerTxt;
        private float swayTimer;

        public float ArrivalSeconds => arrivalSeconds;
        public bool LuggageOpened => luggageOpened;
        public bool TrainStopped => trainStopped;

        public void ConfigureTrain(KeyItem keyItem, Transform exitDoor, LockerController targetLocker, Transform cabin)
        {
            trainKey = keyItem;
            compartmentDoor = exitDoor;
            locker = targetLocker;
            cabinRoot = cabin;
            if (trainKey != null) trainKey.SetRevealed(false);
            if (locker != null) locker.ConfigureExternalLock("Stop the runaway train at the Brake Panel first.");
        }

        private void Start()
        {
            EnsureHud();
            EnsureLuggageModal();
        }

        private void Update()
        {
            if (trainStopped) return;
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing) return;

            swayTimer += Time.deltaTime;
            if (cabinRoot != null)
            {
                cabinRoot.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(swayTimer * 3.1f) * 0.45f);
            }

            arrivalSeconds = Mathf.Max(0f, arrivalSeconds - Time.deltaTime);
            if (hudTimerTxt != null)
            {
                int mins = Mathf.FloorToInt(arrivalSeconds / 60f);
                int secs = Mathf.FloorToInt(arrivalSeconds % 60f);
                hudTimerTxt.text = $"STATION ARRIVAL: {mins:00}:{secs:00}\n{(luggageOpened ? "Brake Key Ready -> Stop Train!" : "Inspect Ticket, Clock & Map -> Suitcase")}";
            }

            if (arrivalSeconds <= 0f)
            {
                TriggerStationMissReset();
            }
        }

        public void ForceTimeoutForTest() => TriggerStationMissReset();

        private void TriggerStationMissReset()
        {
            arrivalSeconds = 240f;
            AudioManager.Instance?.PlaySfx(SfxType.AlarmSiren);
            UIManager.Instance?.ShowToast("Train passed the junction! Loop reset — inspect clues quickly!", true, 2.8f);
        }

        public void OpenLuggagePrompt()
        {
            if (luggageOpened) { UIManager.Instance?.ShowToast("Suitcase already opened.", false); return; }
            if (luggageModal != null)
            {
                if (codeInput != null) codeInput.text = "";
                luggageModal.SetActive(true);
                GameManager.Instance?.SetState(GameState.PuzzleModal);
            }
        }

        public bool SubmitLuggageCode(string code)
        {
            if (luggageOpened) return true;
            if (code == LuggageCode)
            {
                luggageOpened = true;
                if (luggageModal != null) luggageModal.SetActive(false);
                if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.PuzzleModal)
                    GameManager.Instance.SetState(GameState.Playing);
                if (trainKey != null) trainKey.SetRevealed(true);
                StageObjectiveHUD.Instance?.SetStepCompleted(0);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Suitcase Unlocked! Collect the Brake Control Key!", false, 3.0f);
                return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Wrong Luggage Code! Check Ticket (5), Clock (2), Map (9).", true, 2.4f);
            return false;
        }

        public bool TryActivateBrake()
        {
            if (trainStopped) return true;
            if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(BrakeKeyId))
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Brake Panel Locked! Unlock the Suitcase and collect the Brake Key.", true, 2.6f);
                return false;
            }

            InventoryManager.Instance.MarkKeyUsed(BrakeKeyId);
            trainStopped = true;
            if (cabinRoot != null) cabinRoot.localRotation = Quaternion.identity;
            StartCoroutine(BrakeSequenceRoutine());
            return true;
        }

        private IEnumerator BrakeSequenceRoutine()
        {
            AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
            if (compartmentDoor != null) compartmentDoor.localPosition += new Vector3(1.1f, 0f, 0f);
            if (locker != null) locker.SetExternalMechanismSolved(true);
            StageObjectiveHUD.Instance?.SetStepCompleted(1);
            StageObjectiveHUD.Instance?.SetStepCompleted(2);
            if (hudTimerTxt != null) hudTimerTxt.text = "TRAIN HALTED!\nExit Compartment -> Open Final Locker";
            UIManager.Instance?.ShowToast("Emergency Brakes Applied! Train stopped & Locker unlocked!", false, 3.5f);
            yield return null;
        }

        public string GetNextTrainHint()
        {
            if (!luggageOpened)
                return "Combine Ticket (5), Clock hour (2), and Map platform (9): suitcase code is 529.";
            if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(BrakeKeyId))
                return "Pick up the Brake Control Key inside the opened suitcase.";
            if (!trainStopped)
                return "Use the Brake Control Key on the Locomotive Brake Panel.";
            return "Step through the opened compartment door and open the Final Locker.";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("TrainArrivalCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -86f); rt.sizeDelta = new Vector2(430f, 64f);
            card.GetComponent<Image>().color = new Color(0.14f, 0.08f, 0.04f, 0.90f);
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTimerTxt = t.GetComponent<TextMeshProUGUI>(); hudTimerTxt.fontSize = 15f; hudTimerTxt.color = Palette.GoldAccent; hudTimerTxt.alignment = TextAlignmentOptions.Center;
        }

        private void EnsureLuggageModal()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            if (c == null) return;
            luggageModal = new GameObject("TrainLuggageModal", typeof(RectTransform), typeof(Image));
            luggageModal.transform.SetParent(c.transform, false);
            var rt = luggageModal.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f); rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(360f, 220f);
            luggageModal.GetComponent<Image>().color = new Color(0.08f, 0.09f, 0.12f, 0.96f);

            var titleGo = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI));
            titleGo.transform.SetParent(luggageModal.transform, false);
            var trt = titleGo.GetComponent<RectTransform>(); trt.anchoredPosition = new Vector2(0f, 70f); trt.sizeDelta = new Vector2(320f, 40f);
            var tt = titleGo.GetComponent<TextMeshProUGUI>(); tt.text = "SUITCASE COMBINATION (3 DIGITS)"; tt.fontSize = 18f; tt.color = Palette.GoldAccent; tt.alignment = TextAlignmentOptions.Center;

            var inGo = new GameObject("Input", typeof(RectTransform), typeof(Image), typeof(TMP_InputField));
            inGo.transform.SetParent(luggageModal.transform, false);
            var irt = inGo.GetComponent<RectTransform>(); irt.anchoredPosition = new Vector2(0f, 15f); irt.sizeDelta = new Vector2(220f, 46f);
            inGo.GetComponent<Image>().color = new Color(0.16f, 0.18f, 0.24f, 1f);
            var txtArea = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            txtArea.transform.SetParent(inGo.transform, false);
            var tart = txtArea.GetComponent<RectTransform>(); tart.anchorMin = Vector2.zero; tart.anchorMax = Vector2.one; tart.offsetMin = new Vector2(8, 2); tart.offsetMax = new Vector2(-8, -2);
            var it = txtArea.GetComponent<TextMeshProUGUI>(); it.fontSize = 22f; it.color = Color.white; it.alignment = TextAlignmentOptions.Center;
            codeInput = inGo.GetComponent<TMP_InputField>();
            codeInput.textComponent = it; codeInput.characterLimit = 3;

            CreateBtn(luggageModal.transform, "UNLOCK", new Vector2(-75f, -55f), new Color(0.18f, 0.55f, 0.34f, 1f), () => SubmitLuggageCode(codeInput != null ? codeInput.text : ""));
            CreateBtn(luggageModal.transform, "CLOSE", new Vector2(75f, -55f), new Color(0.45f, 0.2f, 0.2f, 1f), () =>
            {
                luggageModal.SetActive(false);
                GameManager.Instance?.SetState(GameState.Playing);
            });
            luggageModal.SetActive(false);
        }

        private void CreateBtn(Transform parent, string label, Vector2 pos, Color bg, UnityEngine.Events.UnityAction act)
        {
            var go = new GameObject("B_" + label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(130f, 44f);
            go.GetComponent<Image>().color = bg;
            var tGo = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(go.transform, false);
            var tr = tGo.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var txt = tGo.GetComponent<TextMeshProUGUI>(); txt.text = label; txt.fontSize = 16f; txt.color = Palette.IvoryText; txt.alignment = TextAlignmentOptions.Center;
            go.GetComponent<Button>().onClick.AddListener(act);
        }
    }
}
