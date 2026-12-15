using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Controls Main Menu, Stage Select, In-Game HUD, Inventory bar, Inspect modal,
    /// Password Keypad modal, Settings, Profile, Pause, and Stage Completed UI.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("Core Panels")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject stageSelectPanel;
        [SerializeField] private GameObject hudPanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject profilePanel;
        [SerializeField] private GameObject inspectPanel;
        [SerializeField] private GameObject keypadPanel;
        [SerializeField] private GameObject stageCompletePanel;

        [Header("Main Menu Buttons")]
        [SerializeField] private UnityEngine.UI.Button playButton;
        [SerializeField] private UnityEngine.UI.Button mainSettingsButton;
        [SerializeField] private UnityEngine.UI.Button profileButton;
        [SerializeField] private UnityEngine.UI.Button exitButton;

        [Header("Stage Select UI")]
        [SerializeField] private UnityEngine.UI.Button[] stageButtons = new UnityEngine.UI.Button[3];
        [SerializeField] private GameObject[] stageLockOverlays = new GameObject[3];
        [SerializeField] private GameObject[] stageCompletedBadges = new GameObject[3];
        [SerializeField] private TextMeshProUGUI[] stageStatusTexts = new TextMeshProUGUI[3];
        [SerializeField] private UnityEngine.UI.Button stageSelectBackButton;

        [Header("HUD Elements")]
        [SerializeField] private TextMeshProUGUI stageHeaderText;
        [SerializeField] private TextMeshProUGUI objectiveText;
        [SerializeField] private UnityEngine.UI.Button interactButton;
        [SerializeField] private TextMeshProUGUI interactButtonLabel;
        [SerializeField] private UnityEngine.UI.Button inventoryToggleButton;
        [SerializeField] private GameObject inventoryDrawer;
        [SerializeField] private Transform inventorySlotsRoot;
        [SerializeField] private UnityEngine.UI.Button hintButton;
        [SerializeField] private UnityEngine.UI.Button pauseButton;
        [SerializeField] private UnityEngine.UI.Button hudSettingsButton;
        [SerializeField] private MobileJoystick mobileJoystick;
        [SerializeField] private GameObject toastBanner;
        [SerializeField] private UnityEngine.UI.Image toastBackground;
        [SerializeField] private TextMeshProUGUI toastText;

        [Header("Inspect UI")]
        [SerializeField] private TextMeshProUGUI inspectTitleText;
        [SerializeField] private TextMeshProUGUI inspectBodyText;
        [SerializeField] private UnityEngine.UI.Button inspectCloseButton;

        [Header("Keypad UI")]
        [SerializeField] private TextMeshProUGUI keypadDisplayText;
        [SerializeField] private TextMeshProUGUI keypadFeedbackText;
        [SerializeField] private UnityEngine.UI.Button[] keypadDigitButtons = new UnityEngine.UI.Button[10];
        [SerializeField] private UnityEngine.UI.Button keypadClearButton;
        [SerializeField] private UnityEngine.UI.Button keypadBackspaceButton;
        [SerializeField] private UnityEngine.UI.Button keypadSubmitButton;
        [SerializeField] private UnityEngine.UI.Button keypadCloseButton;

        [Header("Pause UI")]
        [SerializeField] private UnityEngine.UI.Button resumeButton;
        [SerializeField] private UnityEngine.UI.Button restartButton;
        [SerializeField] private UnityEngine.UI.Button pauseSettingsButton;
        [SerializeField] private UnityEngine.UI.Button pauseMainMenuButton;

        [Header("Settings UI")]
        [SerializeField] private UnityEngine.UI.Slider musicSlider;
        [SerializeField] private UnityEngine.UI.Slider sfxSlider;
        [SerializeField] private UnityEngine.UI.Slider sensitivitySlider;
        [SerializeField] private UnityEngine.UI.Button settingsCloseButton;

        [Header("Profile UI")]
        [SerializeField] private TMP_InputField playerNameInput;
        [SerializeField] private TextMeshProUGUI profileSummaryText;
        [SerializeField] private TextMeshProUGUI cloudStatusText;
        [SerializeField] private UnityEngine.UI.Button cloudSyncButton;
        [SerializeField] private UnityEngine.UI.Button resetProgressButton;
        [SerializeField] private UnityEngine.UI.Button profileCloseButton;

        [Header("Stage Completed UI")]
        [SerializeField] private TextMeshProUGUI completeTitleText;
        [SerializeField] private TextMeshProUGUI completeMessageText;
        [SerializeField] private TextMeshProUGUI completeStatsText;
        [SerializeField] private RectTransform[] rewardStars = new RectTransform[3];
        [SerializeField] private UnityEngine.UI.Button nextStageButton;
        [SerializeField] private TextMeshProUGUI nextStageButtonLabel;
        [SerializeField] private UnityEngine.UI.Button replayStageButton;
        [SerializeField] private UnityEngine.UI.Button completeMainMenuButton;

        [Header("Inventory Slot Styling")]
        [SerializeField] private Sprite defaultKeyIcon;

        private readonly List<GameObject> spawnedInventorySlots = new List<GameObject>();
        private PasswordLockController activePasswordLock;
        private string keypadBuffer = "";
        private Coroutine toastCoroutine;
        private bool settingsOpenedFromPause;
        private bool inventoryExpanded = true;

        public MobileJoystick Joystick => mobileJoystick;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            WireButtons();

            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.OnInventoryChanged += RefreshInventoryUI;
            }
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.OnProgressChanged += RefreshProgressionUI;
            }

            bool isMainMenu = GameManager.Instance == null || GameManager.Instance.CurrentState == GameState.MainMenu;
            ShowRootContext(isMainMenu);
            RefreshInventoryUI();
            RefreshProgressionUI();
            UpdateInteractionPrompt(null);
        }

        private void OnDestroy()
        {
            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.OnInventoryChanged -= RefreshInventoryUI;
            }
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.OnProgressChanged -= RefreshProgressionUI;
            }
            if (Instance == this) Instance = null;
        }

        private void WireButtons()
        {
            BindClick(playButton, () => OpenStageSelect());
            BindClick(mainSettingsButton, () => OpenSettings(false));
            BindClick(profileButton, () => OpenProfile());
            BindClick(exitButton, () => GameManager.Instance?.QuitGame());
            BindClick(stageSelectBackButton, () => ShowRootContext(true));

            for (int i = 0; i < stageButtons.Length; i++)
            {
                int stageNum = i + 1;
                BindClick(stageButtons[i], () =>
                {
                    if (SaveManager.Instance != null && !SaveManager.Instance.IsStageUnlocked(stageNum))
                    {
                        AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                        return;
                    }
                    GameManager.Instance?.LoadStage(stageNum);
                });
            }

            BindClick(interactButton, () => InteractionManager.Instance?.TriggerCurrentInteraction());
            BindClick(inventoryToggleButton, ToggleInventoryDrawer);
            BindClick(hintButton, OnHintClicked);
            BindClick(pauseButton, OpenPause);
            BindClick(hudSettingsButton, () => OpenSettings(false));

            BindClick(inspectCloseButton, () => InteractionManager.Instance?.EndInspect());

            for (int d = 0; d < keypadDigitButtons.Length; d++)
            {
                int digit = d;
                BindClick(keypadDigitButtons[d], () => AppendKeypadDigit(digit));
            }
            BindClick(keypadClearButton, ClearKeypad);
            BindClick(keypadBackspaceButton, BackspaceKeypad);
            BindClick(keypadSubmitButton, SubmitKeypad);
            BindClick(keypadCloseButton, CloseKeypadPanel);

            BindClick(resumeButton, ClosePause);
            BindClick(restartButton, () => GameManager.Instance?.RestartCurrentStage());
            BindClick(pauseSettingsButton, () => OpenSettings(true));
            BindClick(pauseMainMenuButton, () => GameManager.Instance?.LoadMainMenu());

            BindClick(settingsCloseButton, CloseSettings);
            if (musicSlider != null) musicSlider.onValueChanged.AddListener(_ => ApplyAudioSliders());
            if (sfxSlider != null) sfxSlider.onValueChanged.AddListener(_ => ApplyAudioSliders());
            if (sensitivitySlider != null) sensitivitySlider.onValueChanged.AddListener(_ => ApplyAudioSliders());

            BindClick(cloudSyncButton, () =>
            {
                SaveManager.Instance?.SyncWithCloud();
                RefreshProfileUI();
            });
            BindClick(resetProgressButton, () =>
            {
                SaveManager.Instance?.ResetAllProgress();
                RefreshProgressionUI();
                RefreshProfileUI();
                ShowToast("Progress reset. Stage 1 is unlocked.", false);
            });
            BindClick(profileCloseButton, () => SetActiveSafe(profilePanel, false));

            BindClick(nextStageButton, () =>
            {
                if (GameManager.Instance != null && GameManager.Instance.CurrentStageNumber < SaveManager.MaxSupportedStages)
                    GameManager.Instance.LoadNextStage();
                else
                    GameManager.Instance?.LoadMainMenu();
            });
            BindClick(replayStageButton, () => GameManager.Instance?.RestartCurrentStage());
            BindClick(completeMainMenuButton, () => GameManager.Instance?.LoadMainMenu());
        }

        private static void BindClick(UnityEngine.UI.Button btn, UnityEngine.Events.UnityAction action)
        {
            if (btn == null) return;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() =>
            {
                AudioManager.Instance?.PlaySfx(SfxType.UiClick);
                action?.Invoke();
            });
        }

        public void BindStage(StageManager stage)
        {
            if (stage == null || stage.Config == null) return;
            if (stageHeaderText != null) stageHeaderText.text = stage.Config.stageTitle;
            if (objectiveText != null) objectiveText.text = stage.Config.objectiveText;
            ShowRootContext(false);
        }

        private void ShowRootContext(bool isMainMenu)
        {
            SetActiveSafe(mainMenuPanel, isMainMenu);
            SetActiveSafe(stageSelectPanel, false);
            SetActiveSafe(hudPanel, !isMainMenu);
            SetActiveSafe(pausePanel, false);
            SetActiveSafe(settingsPanel, false);
            SetActiveSafe(profilePanel, false);
            SetActiveSafe(inspectPanel, false);
            SetActiveSafe(keypadPanel, false);
            SetActiveSafe(stageCompletePanel, false);
            SetActiveSafe(toastBanner, false);
            if (inventoryDrawer != null) inventoryDrawer.SetActive(inventoryExpanded);
        }

        private void OpenStageSelect()
        {
            SetActiveSafe(mainMenuPanel, false);
            SetActiveSafe(stageSelectPanel, true);
            RefreshProgressionUI();
        }

        private void RefreshProgressionUI()
        {
            if (SaveManager.Instance == null) return;
            for (int i = 0; i < stageButtons.Length; i++)
            {
                int stageNum = i + 1;
                bool unlocked = SaveManager.Instance.IsStageUnlocked(stageNum);
                bool completed = SaveManager.Instance.IsStageCompleted(stageNum);

                if (stageButtons[i] != null) stageButtons[i].interactable = unlocked;
                if (stageLockOverlays != null && i < stageLockOverlays.Length && stageLockOverlays[i] != null)
                    stageLockOverlays[i].SetActive(!unlocked);
                if (stageCompletedBadges != null && i < stageCompletedBadges.Length && stageCompletedBadges[i] != null)
                    stageCompletedBadges[i].SetActive(completed);
                if (stageStatusTexts != null && i < stageStatusTexts.Length && stageStatusTexts[i] != null)
                {
                    stageStatusTexts[i].text = completed ? "COMPLETED" : (unlocked ? "UNLOCKED - TAP TO PLAY" : $"LOCKED (Complete Stage {stageNum - 1})");
                    stageStatusTexts[i].color = completed ? Palette.EmeraldSuccess : (unlocked ? Palette.BrassHighlight : Palette.PewterText);
                }
            }
        }

        public void UpdateInteractionPrompt(InteractiveObject target)
        {
            if (interactButton == null) return;
            bool show = target != null;
            interactButton.gameObject.SetActive(show);
            if (show && interactButtonLabel != null)
            {
                interactButtonLabel.text = target.ActionLabel.ToUpperInvariant();
            }
        }

        private void ToggleInventoryDrawer()
        {
            inventoryExpanded = !inventoryExpanded;
            if (inventoryDrawer != null) inventoryDrawer.SetActive(inventoryExpanded);
        }

        public void RefreshInventoryUI()
        {
            for (int i = 0; i < spawnedInventorySlots.Count; i++)
            {
                if (spawnedInventorySlots[i] != null) Destroy(spawnedInventorySlots[i]);
            }
            spawnedInventorySlots.Clear();

            if (inventorySlotsRoot == null || InventoryManager.Instance == null) return;

            var keys = InventoryManager.Instance.CollectedKeys;
            if (keys.Count == 0)
            {
                CreateEmptySlotMessage();
                return;
            }

            for (int i = 0; i < keys.Count; i++)
            {
                CreateKeySlot(keys[i], InventoryManager.Instance.SelectedKeyId == keys[i].keyId);
            }
        }

        private void CreateEmptySlotMessage()
        {
            GameObject go = new GameObject("EmptyInventoryHint", typeof(RectTransform));
            go.transform.SetParent(inventorySlotsRoot, false);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(260f, 74f);
            var txt = go.AddComponent<TextMeshProUGUI>();
            txt.text = "Inventory Empty - Find Hidden Keys";
            txt.fontSize = 16f;
            txt.color = Palette.PewterText;
            txt.alignment = TextAlignmentOptions.Center;
            txt.raycastTarget = false;
            spawnedInventorySlots.Add(go);
        }

        private void CreateKeySlot(KeyData key, bool isSelected)
        {
            GameObject slotGo = new GameObject($"Slot_{key.keyId}", typeof(RectTransform));
            slotGo.transform.SetParent(inventorySlotsRoot, false);
            RectTransform rt = slotGo.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(150f, 78f);

            UnityEngine.UI.Image bg = slotGo.AddComponent<UnityEngine.UI.Image>();
            bg.color = key.isUsed
                ? new Color(0.14f, 0.17f, 0.22f, 0.7f)
                : (isSelected ? Palette.BrassAccent : Palette.SlateSurface);

            UnityEngine.UI.Button btn = slotGo.AddComponent<UnityEngine.UI.Button>();
            btn.interactable = !key.isUsed;
            string capturedId = key.keyId;
            btn.onClick.AddListener(() =>
            {
                AudioManager.Instance?.PlaySfx(SfxType.UiClick);
                InventoryManager.Instance?.ToggleKeySelection(capturedId);
            });

            // Icon
            GameObject iconGo = new GameObject("Icon", typeof(RectTransform));
            iconGo.transform.SetParent(slotGo.transform, false);
            RectTransform iconRt = iconGo.GetComponent<RectTransform>();
            iconRt.anchorMin = new Vector2(0.06f, 0.16f);
            iconRt.anchorMax = new Vector2(0.36f, 0.84f);
            iconRt.offsetMin = Vector2.zero;
            iconRt.offsetMax = Vector2.zero;
            UnityEngine.UI.Image iconImg = iconGo.AddComponent<UnityEngine.UI.Image>();
            iconImg.sprite = key.icon != null ? key.icon : defaultKeyIcon;
            iconImg.preserveAspect = true;
            iconImg.color = key.isUsed ? new Color(0.5f, 0.5f, 0.5f, 0.6f) : key.tintColor;
            iconImg.raycastTarget = false;

            // Label
            GameObject lblGo = new GameObject("Label", typeof(RectTransform));
            lblGo.transform.SetParent(slotGo.transform, false);
            RectTransform lblRt = lblGo.GetComponent<RectTransform>();
            lblRt.anchorMin = new Vector2(0.38f, 0.08f);
            lblRt.anchorMax = new Vector2(0.95f, 0.92f);
            lblRt.offsetMin = Vector2.zero;
            lblRt.offsetMax = Vector2.zero;
            TextMeshProUGUI lbl = lblGo.AddComponent<TextMeshProUGUI>();
            lbl.text = key.isUsed ? $"{key.displayName}\n<color=#38B87C>[USED]</color>" : (isSelected ? $"{key.displayName}\n<color=#12161F><b>SELECTED</b></color>" : key.displayName);
            lbl.fontSize = 14f;
            lbl.color = isSelected && !key.isUsed ? Palette.ObsidianBg : Palette.IvoryText;
            lbl.alignment = TextAlignmentOptions.Left;
            lbl.raycastTarget = false;

            spawnedInventorySlots.Add(slotGo);
        }

        private void OnHintClicked()
        {
            if (StageManager.Instance == null) return;
            string hint = StageManager.Instance.RequestHint();
            ShowToast($"Hint: {hint}", false, 4.5f);
        }

        public void ShowToast(string message, bool isError = false, float duration = 2.8f)
        {
            if (toastBanner == null || toastText == null) return;
            if (toastCoroutine != null) StopCoroutine(toastCoroutine);
            toastCoroutine = StartCoroutine(ToastRoutine(message, isError, duration));
        }

        private IEnumerator ToastRoutine(string message, bool isError, float duration)
        {
            toastBanner.SetActive(true);
            toastText.text = message;
            if (toastBackground != null)
            {
                toastBackground.color = isError
                    ? new Color(Palette.CrimsonAlert.r, Palette.CrimsonAlert.g, Palette.CrimsonAlert.b, 0.92f)
                    : new Color(Palette.CharcoalCard.r, Palette.CharcoalCard.g, Palette.CharcoalCard.b, 0.94f);
            }
            yield return new WaitForSecondsRealtime(duration);
            toastBanner.SetActive(false);
        }

        public void ShowInspectPanel(string title, string body)
        {
            SetActiveSafe(inspectPanel, true);
            if (inspectTitleText != null) inspectTitleText.text = title;
            if (inspectBodyText != null) inspectBodyText.text = body;
        }

        public void HideInspectPanel()
        {
            SetActiveSafe(inspectPanel, false);
        }

        public void ShowKeypadPanel(PasswordLockController passwordLock)
        {
            activePasswordLock = passwordLock;
            keypadBuffer = "";
            SetActiveSafe(keypadPanel, true);
            if (keypadFeedbackText != null)
            {
                keypadFeedbackText.text = $"Locker Clue: {passwordLock.DisplayMask}";
                keypadFeedbackText.color = Palette.PewterText;
            }
            RefreshKeypadReadout();
        }

        public void CloseKeypadPanel()
        {
            SetActiveSafe(keypadPanel, false);
            activePasswordLock = null;
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Keypad)
            {
                GameManager.Instance.SetState(GameState.Playing);
            }
        }

        private void AppendKeypadDigit(int digit)
        {
            if (activePasswordLock == null) return;
            int maxLen = activePasswordLock.ExpectedPassword.Length;
            if (keypadBuffer.Length >= maxLen) return;
            keypadBuffer += digit.ToString();
            AudioManager.Instance?.PlaySfx(SfxType.KeypadBeep);
            RefreshKeypadReadout();
        }

        private void BackspaceKeypad()
        {
            if (keypadBuffer.Length > 0)
            {
                keypadBuffer = keypadBuffer.Substring(0, keypadBuffer.Length - 1);
                RefreshKeypadReadout();
            }
        }

        private void ClearKeypad()
        {
            keypadBuffer = "";
            RefreshKeypadReadout();
        }

        private void SubmitKeypad()
        {
            if (activePasswordLock == null) return;
            if (activePasswordLock.SubmitPassword(keypadBuffer, out string feedback))
            {
                if (keypadFeedbackText != null)
                {
                    keypadFeedbackText.text = feedback;
                    keypadFeedbackText.color = Palette.EmeraldSuccess;
                }
                SetActiveSafe(keypadPanel, false);
                ShowToast(feedback, false);
            }
            else
            {
                if (keypadFeedbackText != null)
                {
                    keypadFeedbackText.text = feedback;
                    keypadFeedbackText.color = Palette.CrimsonAlert;
                }
                ShowToast(feedback, true);
            }
        }

        private void RefreshKeypadReadout()
        {
            if (keypadDisplayText == null || activePasswordLock == null) return;
            int len = activePasswordLock.ExpectedPassword.Length;
            string padded = keypadBuffer.PadRight(len, '_');
            keypadDisplayText.text = string.Join(" ", padded.ToCharArray());
        }

        private void OpenPause()
        {
            GameManager.Instance?.SetState(GameState.Paused);
            SetActiveSafe(pausePanel, true);
        }

        private void ClosePause()
        {
            SetActiveSafe(pausePanel, false);
            GameManager.Instance?.SetState(GameState.Playing);
        }

        private void OpenSettings(bool fromPause)
        {
            settingsOpenedFromPause = fromPause;
            if (fromPause) SetActiveSafe(pausePanel, false);
            SetActiveSafe(settingsPanel, true);

            if (SaveManager.Instance != null)
            {
                if (musicSlider != null) musicSlider.SetValueWithoutNotify(SaveManager.Instance.Data.musicVolume);
                if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(SaveManager.Instance.Data.sfxVolume);
                if (sensitivitySlider != null) sensitivitySlider.SetValueWithoutNotify(SaveManager.Instance.Data.lookSensitivity);
            }
        }

        private void ApplyAudioSliders()
        {
            float m = musicSlider != null ? musicSlider.value : 0.7f;
            float s = sfxSlider != null ? sfxSlider.value : 0.85f;
            float sens = sensitivitySlider != null ? sensitivitySlider.value : 1f;
            AudioManager.Instance?.SetVolumes(m, s);
            SaveManager.Instance?.SetSettings(m, s, sens);
        }

        private void CloseSettings()
        {
            ApplyAudioSliders();
            SetActiveSafe(settingsPanel, false);
            if (settingsOpenedFromPause) SetActiveSafe(pausePanel, true);
        }

        private void OpenProfile()
        {
            SetActiveSafe(profilePanel, true);
            RefreshProfileUI();
        }

        private void RefreshProfileUI()
        {
            if (SaveManager.Instance == null) return;
            var d = SaveManager.Instance.Data;
            if (playerNameInput != null)
            {
                playerNameInput.SetTextWithoutNotify(d.playerName);
                playerNameInput.onEndEdit.RemoveAllListeners();
                playerNameInput.onEndEdit.AddListener(val => SaveManager.Instance.SetPlayerName(val));
            }
            int doneCount = 0;
            for (int i = 0; i < SaveManager.MaxSupportedStages; i++)
            {
                if (SaveManager.Instance.IsStageCompleted(i + 1)) doneCount++;
            }
            if (profileSummaryText != null)
            {
                profileSummaryText.text = $"Completed Stages: {doneCount} / {SaveManager.MaxSupportedStages}\nHighest Unlocked: Stage {d.highestUnlockedStage}";
            }
            if (cloudStatusText != null)
            {
                cloudStatusText.text = SaveManager.Instance.CloudProvider.ProviderStatus;
            }
        }

        public void ShowStageCompleted(StageConfig config, float elapsedSeconds, int hintsUsed)
        {
            SetActiveSafe(hudPanel, false);
            SetActiveSafe(inspectPanel, false);
            SetActiveSafe(keypadPanel, false);
            SetActiveSafe(stageCompletePanel, true);

            int stageNum = config != null ? config.stageNumber : 1;
            bool hasNext = stageNum < SaveManager.MaxSupportedStages;

            if (completeTitleText != null) completeTitleText.text = $"STAGE {stageNum} COMPLETED!";
            if (completeMessageText != null)
            {
                completeMessageText.text = hasNext
                    ? (config != null ? config.completionMessage : $"Stage {stageNum + 1} Unlocked!")
                    : "All three currently available stages are completed! Stay tuned for future updates.";
            }

            int mins = Mathf.FloorToInt(elapsedSeconds / 60f);
            int secs = Mathf.FloorToInt(elapsedSeconds % 60f);
            if (completeStatsText != null)
            {
                completeStatsText.text = $"Clear Time: {mins:00}:{secs:00}   |   Hints Used: {hintsUsed}";
            }

            if (nextStageButton != null) nextStageButton.gameObject.SetActive(hasNext);
            if (nextStageButtonLabel != null && hasNext) nextStageButtonLabel.text = $"NEXT: STAGE {stageNum + 1}";

            StartCoroutine(AnimateRewardStarsRoutine(hintsUsed));
        }

        private IEnumerator AnimateRewardStarsRoutine(int hintsUsed)
        {
            int earnedStars = hintsUsed == 0 ? 3 : (hintsUsed == 1 ? 2 : 1);
            for (int i = 0; i < rewardStars.Length; i++)
            {
                if (rewardStars[i] == null) continue;
                rewardStars[i].localScale = Vector3.zero;
                UnityEngine.UI.Image img = rewardStars[i].GetComponent<UnityEngine.UI.Image>();
                if (img != null) img.color = (i < earnedStars) ? Palette.BrassAccent : new Color(0.25f, 0.28f, 0.35f, 0.6f);
            }

            for (int i = 0; i < rewardStars.Length; i++)
            {
                if (rewardStars[i] == null) continue;
                float t = 0f;
                const float dur = 0.28f;
                while (t < dur)
                {
                    t += Time.unscaledDeltaTime;
                    float u = Mathf.Clamp01(t / dur);
                    float s = Mathf.Sin(u * Mathf.PI * 0.65f) * 1.15f;
                    rewardStars[i].localScale = Vector3.one * Mathf.Lerp(s, 1f, u);
                    yield return null;
                }
                rewardStars[i].localScale = Vector3.one;
            }
        }

        private static void SetActiveSafe(GameObject go, bool active)
        {
            if (go != null) go.SetActive(active);
        }
    }
}
