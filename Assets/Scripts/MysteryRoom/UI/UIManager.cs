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
        [SerializeField] private GameObject wirePuzzlePanel;
        [SerializeField] private GameObject stageCompletePanel;
        [SerializeField] private GameObject finalVictoryPanel;

        [Header("Main Menu Buttons")]
        [SerializeField] private UnityEngine.UI.Button playButton;
        [SerializeField] private UnityEngine.UI.Button mainSettingsButton;
        [SerializeField] private UnityEngine.UI.Button profileButton;
        [SerializeField] private UnityEngine.UI.Button exitButton;

        [Header("Stage Select UI")]
        [SerializeField] private UnityEngine.UI.Button[] stageButtons = new UnityEngine.UI.Button[100];
        [SerializeField] private GameObject[] stageLockOverlays = new GameObject[100];
        [SerializeField] private GameObject[] stageCompletedBadges = new GameObject[100];
        [SerializeField] private TextMeshProUGUI[] stageStatusTexts = new TextMeshProUGUI[100];
        [SerializeField] private UnityEngine.UI.Button stageSelectBackButton;
        [SerializeField] private UnityEngine.UI.Button stageSelectPage1Button;
        [SerializeField] private UnityEngine.UI.Button stageSelectPage2Button;
        [SerializeField] private TextMeshProUGUI stageSelectPageLabel;

        [Header("HUD Elements")]
        [SerializeField] private TextMeshProUGUI stageHeaderText;
        [SerializeField] private TextMeshProUGUI objectiveText;
        [SerializeField] private UnityEngine.UI.Button interactButton;
        [SerializeField] private TextMeshProUGUI interactButtonLabel;
        [SerializeField] private UnityEngine.UI.Button inventoryToggleButton;
        [SerializeField] private GameObject inventoryDrawer;
        [SerializeField] private Transform inventorySlotsRoot;
        [SerializeField] private UnityEngine.UI.Button hintButton;
        [SerializeField] private UnityEngine.UI.Button clueButton;
        [SerializeField] private UnityEngine.UI.Button pauseButton;
        [SerializeField] private UnityEngine.UI.Button hudSettingsButton;
        [SerializeField] private MobileJoystick mobileJoystick;
        [SerializeField] private GameObject toastBanner;
        [SerializeField] private UnityEngine.UI.Image toastBackground;
        [SerializeField] private TextMeshProUGUI toastText;

        [Header("Coin & Clue System UI")]
        [SerializeField] private CoinCounterUI coinCounterUI;
        [SerializeField] private CluePurchaseUI cluePurchaseUI;
        [SerializeField] private RectTransform coinFlightLayer;
        [SerializeField] private Sprite coinIconSprite;
        [SerializeField] private TextMeshProUGUI completeCoinRewardText;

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

        [Header("Wire Puzzle UI (Stage 9)")]
        [SerializeField] private TextMeshProUGUI wireStatusText;
        [SerializeField] private TextMeshProUGUI wireSequenceText;
        [SerializeField] private UnityEngine.UI.Button wireGreenButton;
        [SerializeField] private UnityEngine.UI.Button wireRedButton;
        [SerializeField] private UnityEngine.UI.Button wireBlueButton;
        [SerializeField] private UnityEngine.UI.Button wireResetButton;
        [SerializeField] private UnityEngine.UI.Button wireCloseButton;

        [Header("Final Victory UI (Stage 100)")]
        [SerializeField] private RectTransform[] victoryStageIcons = new RectTransform[100];
        [SerializeField] private TextMeshProUGUI victoryCoinsText;
        [SerializeField] private TextMeshProUGUI victoryStagesText;
        [SerializeField] private RectTransform victoryConfettiRoot;
        [SerializeField] private UnityEngine.UI.Button victoryReplayButton;
        [SerializeField] private UnityEngine.UI.Button victoryMainMenuButton;

        [Header("Inventory Slot Styling")]
        [SerializeField] private Sprite defaultKeyIcon;

        private struct TmpOriginalState
        {
            public string text;
            public bool autoSize;
            public float fontSize;
            public float fontSizeMin;
            public float fontSizeMax;
        }

        private readonly List<GameObject> spawnedInventorySlots = new List<GameObject>();
        private readonly Dictionary<TextMeshProUGUI, TmpOriginalState> localizedOriginals = new Dictionary<TextMeshProUGUI, TmpOriginalState>();
        private readonly HashSet<TextMeshProUGUI> localizationExcludedTexts = new HashSet<TextMeshProUGUI>();
        private UnityEngine.UI.Image langBtnEnImg;
        private UnityEngine.UI.Image langBtnTaImg;
        private TextMeshProUGUI langBtnEnTxt;
        private TextMeshProUGUI langBtnTaTxt;
        private TextMeshProUGUI mainLangPillTxt;
        private PasswordLockController activePasswordLock;
        private WirePuzzleController activeWirePuzzle;
        private string keypadBuffer = "";
        private Coroutine toastCoroutine;
        private Coroutine confettiCoroutine;
        private bool settingsOpenedFromPause;
        private bool inventoryExpanded = true;
        private int currentStagePage = 0;

        public MobileJoystick Joystick => mobileJoystick;
        public CoinCounterUI CoinCounter => coinCounterUI;
        public CluePurchaseUI CluePopup => cluePurchaseUI;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            WireButtons();
            EnsureToastBannerLayout();
            EnsureLanguageSelectorUI();

            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.OnInventoryChanged += RefreshInventoryUI;
            }
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.OnProgressChanged += RefreshProgressionUI;
            }
            LocalizationManager.OnLanguageChanged += OnLanguageChanged;

            bool isMainMenu = GameManager.Instance == null || GameManager.Instance.CurrentState == GameState.MainMenu;
            ShowRootContext(isMainMenu);
            RefreshInventoryUI();
            RefreshProgressionUI();
            UpdateInteractionPrompt(null);
            ApplyLanguageToAllTexts();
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
            LocalizationManager.OnLanguageChanged -= OnLanguageChanged;
            if (Instance == this) Instance = null;
        }

        private void LateUpdate()
        {
            if (LocalizationManager.IsTamil)
            {
                ApplyLanguageToAllTexts();
            }
        }

        private void WireButtons()
        {
            BindClick(playButton, () => OpenStageSelect());
            BindClick(mainSettingsButton, () => OpenSettings(false));
            BindClick(profileButton, () => OpenProfile());
            BindClick(exitButton, () => GameManager.Instance?.QuitGame());
            BindClick(stageSelectBackButton, () => ShowRootContext(true));
            BindClick(stageSelectPage1Button, () => SetStageSelectPage(currentStagePage - 1));
            BindClick(stageSelectPage2Button, () => SetStageSelectPage(currentStagePage + 1));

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
            if (hintButton != null) hintButton.gameObject.SetActive(false);
            BindClick(clueButton, () => cluePurchaseUI?.OpenConfirmation());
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

            BindClick(wireGreenButton, () => OnWireButtonClicked("Green"));
            BindClick(wireRedButton, () => OnWireButtonClicked("Red"));
            BindClick(wireBlueButton, () => OnWireButtonClicked("Blue"));
            BindClick(wireResetButton, OnWireResetClicked);
            BindClick(wireCloseButton, CloseWirePuzzlePanel);

            BindClick(victoryReplayButton, () => GameManager.Instance?.ReplayGameFromStageOne());
            BindClick(victoryMainMenuButton, () => GameManager.Instance?.LoadMainMenu());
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
            if (objectiveText != null) objectiveText.gameObject.SetActive(false);
            AudioManager.Instance?.PlayStageThemeMusic(stage.Config.stageNumber);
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
            SetActiveSafe(wirePuzzlePanel, false);
            SetActiveSafe(stageCompletePanel, false);
            SetActiveSafe(finalVictoryPanel, false);
            SetActiveSafe(toastBanner, false);
            if (cluePurchaseUI != null) cluePurchaseUI.HideAll();
            if (inventoryDrawer != null) inventoryDrawer.SetActive(inventoryExpanded);
        }

        public void SetStageSelectPage(int page)
        {
            currentStagePage = Mathf.Clamp(page, 0, 9);
            RefreshProgressionUI();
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
            if (stageSelectPageLabel != null)
            {
                int first = currentStagePage * 10 + 1;
                int last = (currentStagePage + 1) * 10;
                stageSelectPageLabel.text = $"STAGES {first} – {last}";
            }
            if (stageSelectPage1Button != null) stageSelectPage1Button.interactable = currentStagePage > 0;
            if (stageSelectPage2Button != null) stageSelectPage2Button.interactable = currentStagePage < 9;

            for (int i = 0; i < stageButtons.Length; i++)
            {
                int stageNum = i + 1;
                bool unlocked = SaveManager.Instance.IsStageUnlocked(stageNum);
                bool completed = SaveManager.Instance.IsStageCompleted(stageNum);
                bool visibleInPage = (i >= currentStagePage * 10) && (i < (currentStagePage + 1) * 10);

                if (stageButtons[i] != null)
                {
                    stageButtons[i].gameObject.SetActive(visibleInPage);
                    stageButtons[i].interactable = unlocked;
                }
                if (stageLockOverlays != null && i < stageLockOverlays.Length && stageLockOverlays[i] != null)
                    stageLockOverlays[i].SetActive(!unlocked);
                if (stageCompletedBadges != null && i < stageCompletedBadges.Length && stageCompletedBadges[i] != null)
                    stageCompletedBadges[i].SetActive(completed);
                if (stageStatusTexts != null && i < stageStatusTexts.Length && stageStatusTexts[i] != null)
                {
                    stageStatusTexts[i].text = completed ? "" : (unlocked ? "TAP TO PLAY" : $"LOCKED (Stage {stageNum - 1})");
                    stageStatusTexts[i].color = unlocked ? Palette.BrassHighlight : Palette.PewterText;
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
            string capturedName = key.displayName;
            string capturedDesc = key.description;
            btn.onClick.AddListener(() =>
            {
                AudioManager.Instance?.PlaySfx(SfxType.UiClick);
                InventoryManager.Instance?.ToggleKeySelection(capturedId);
                if (InventoryManager.Instance != null && InventoryManager.Instance.SelectedKeyId == capturedId && !string.IsNullOrEmpty(capturedDesc))
                    ShowToast($"{capturedName}: {capturedDesc}", false, 2.2f);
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

            // Drag-and-drop key insertion onto 3D KeyholeController in viewport
            var trigger = slotGo.AddComponent<UnityEngine.EventSystems.EventTrigger>();
            var dropEntry = new UnityEngine.EventSystems.EventTrigger.Entry { eventID = UnityEngine.EventSystems.EventTriggerType.EndDrag };
            dropEntry.callback.AddListener(evt =>
            {
                if (Camera.main == null || !(evt is UnityEngine.EventSystems.PointerEventData ped)) return;
                Ray r = Camera.main.ScreenPointToRay(ped.position);
                if (Physics.Raycast(r, out RaycastHit hit, 5f))
                {
                    var kh = hit.collider.GetComponentInParent<KeyholeController>();
                    if (kh != null) kh.TryInsertKeyById(capturedId);
                }
            });
            trigger.triggers.Add(dropEntry);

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
            EnsureToastBannerLayout();
            toastBanner.SetActive(true);
            toastBanner.transform.SetAsLastSibling();
            toastText.text = LocalizationManager.T(message);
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
                keypadFeedbackText.text = passwordLock.PromptLabel;
                keypadFeedbackText.color = Palette.PewterText;
            }
            RefreshKeypadReadout();
        }

        public void ShowWirePuzzlePanel(WirePuzzleController wirePuzzle)
        {
            activeWirePuzzle = wirePuzzle;
            SetActiveSafe(wirePuzzlePanel, true);
            RefreshWirePanelUI("Connect wires in order (1 → 2 → 3)", Palette.PewterText);
        }

        public void CloseWirePuzzlePanel()
        {
            SetActiveSafe(wirePuzzlePanel, false);
            activeWirePuzzle = null;
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.WirePuzzle)
            {
                GameManager.Instance.SetState(GameState.Playing);
            }
        }

        private void OnWireButtonClicked(string colorName)
        {
            if (activeWirePuzzle == null) return;
            bool ok = activeWirePuzzle.TryConnectWire(colorName, out string feedback, out bool wrongOrder);
            RefreshWirePanelUI(feedback, ok ? (activeWirePuzzle.IsPowerActivated ? Palette.EmeraldSuccess : Palette.BrassHighlight) : Palette.CrimsonAlert);
            if (wrongOrder)
            {
                ShowToast(feedback, true);
            }
            else if (activeWirePuzzle.IsPowerActivated)
            {
                ShowToast(feedback, false);
                CloseWirePuzzlePanel();
            }
        }

        private void OnWireResetClicked()
        {
            if (activeWirePuzzle == null) return;
            activeWirePuzzle.ResetConnections();
            RefreshWirePanelUI("Connections reset. Select wire 1.", Palette.PewterText);
        }

        private void RefreshWirePanelUI(string status, Color col)
        {
            if (wireStatusText != null)
            {
                wireStatusText.text = status;
                wireStatusText.color = col;
            }
            if (wireSequenceText != null && activeWirePuzzle != null)
            {
                wireSequenceText.text = activeWirePuzzle.ConnectedSequence.Count == 0
                    ? "Connected: None"
                    : "Connected: " + string.Join(" → ", activeWirePuzzle.ConnectedSequence);
            }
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
                string nextNote = d.highestUnlockedStage > SaveManager.MaxSupportedStages
                    ? $"Stage {d.highestUnlockedStage} (Unlocked!)"
                    : $"Stage {d.highestUnlockedStage}";
                profileSummaryText.text = $"Completed Stages: {doneCount} / {SaveManager.MaxSupportedStages}\nHighest Unlocked: {nextNote}\nGold Coins: {d.coinBalance}";
            }
            if (cloudStatusText != null)
            {
                cloudStatusText.text = SaveManager.Instance.CloudProvider.ProviderStatus;
            }
        }

        public void PlayCoinRewardFlight(Vector3 worldOrigin, int coinAmount)
        {
            if (coinFlightLayer == null || !gameObject.activeInHierarchy) return;
            StartCoroutine(CoinRewardFlightRoutine(worldOrigin, coinAmount));
        }

        private IEnumerator CoinRewardFlightRoutine(Vector3 worldOrigin, int coinAmount)
        {
            Vector3 startScreen = new Vector3(Screen.width * 0.5f, Screen.height * 0.48f, 0f);
            Camera cam = Camera.main;
            if (cam != null)
            {
                Vector3 projected = cam.WorldToScreenPoint(worldOrigin);
                if (projected.z > 0.05f) startScreen = projected;
            }

            Vector3 targetScreen = new Vector3(Screen.width - 110f, Screen.height - 46f, 0f);
            if (coinCounterUI != null && coinCounterUI.IconTargetRect != null)
            {
                targetScreen = RectTransformUtility.WorldToScreenPoint(null, coinCounterUI.IconTargetRect.position);
            }

            const int flyingCount = 10;
            for (int i = 0; i < flyingCount; i++)
            {
                Vector3 jitter = startScreen + new Vector3(Random.Range(-55f, 55f), Random.Range(-40f, 40f), 0f);
                StartCoroutine(SingleFlyingCoinRoutine(jitter, targetScreen, i * 0.045f));
            }
            yield return new WaitForSecondsRealtime(0.85f);
        }

        private IEnumerator SingleFlyingCoinRoutine(Vector3 startScreen, Vector3 targetScreen, float delay)
        {
            if (delay > 0f) yield return new WaitForSecondsRealtime(delay);

            GameObject go = new GameObject("FlyingCoin", typeof(RectTransform));
            go.transform.SetParent(coinFlightLayer, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(44f, 44f);
            UnityEngine.UI.Image img = go.AddComponent<UnityEngine.UI.Image>();
            img.sprite = coinIconSprite;
            img.color = Palette.BrassHighlight;
            img.preserveAspect = true;
            img.raycastTarget = false;

            RectTransform layerRt = coinFlightLayer;
            Vector2 localStart = Vector2.zero;
            Vector2 localTarget = new Vector2(820f, 460f);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(layerRt, startScreen, null, out localStart);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(layerRt, targetScreen, null, out localTarget);
            Vector2 control = (localStart + localTarget) * 0.5f + new Vector2(Random.Range(-110f, 110f), Random.Range(90f, 180f));

            const float duration = 0.62f;
            float elapsed = 0f;
            while (elapsed < duration && go != null)
            {
                elapsed += Time.unscaledDeltaTime;
                float u = Mathf.Clamp01(elapsed / duration);
                float ease = u * u * (3f - 2f * u);
                Vector2 ab = Vector2.Lerp(localStart, control, ease);
                Vector2 bc = Vector2.Lerp(control, localTarget, ease);
                rt.anchoredPosition = Vector2.Lerp(ab, bc, ease);
                rt.localScale = Vector3.one * Mathf.Lerp(1.1f, 0.72f, ease);
                yield return null;
            }
            if (go != null) Destroy(go);
        }

        public void ShowStageCompleted(StageConfig config, float elapsedSeconds, int hintsUsed, int coinsAwarded = 0)
        {
            SetActiveSafe(hudPanel, false);
            SetActiveSafe(inspectPanel, false);
            SetActiveSafe(keypadPanel, false);
            SetActiveSafe(wirePuzzlePanel, false);
            if (cluePurchaseUI != null) cluePurchaseUI.HideAll();

            int stageNum = config != null ? config.stageNumber : 1;
            if (stageNum >= SaveManager.MaxSupportedStages && finalVictoryPanel != null)
            {
                ShowFinalVictoryScreen();
                return;
            }

            SetActiveSafe(stageCompletePanel, true);
            bool hasNext = stageNum < SaveManager.MaxSupportedStages;

            if (completeTitleText != null) completeTitleText.text = $"STAGE {stageNum} COMPLETED!";
            if (completeMessageText != null)
            {
                completeMessageText.text = config != null
                    ? config.completionMessage
                    : (hasNext ? $"Stage {stageNum + 1} Unlocked!" : "All Stages Completed!");
            }

            if (completeCoinRewardText != null)
            {
                completeCoinRewardText.text = coinsAwarded > 0
                    ? $"+{coinsAwarded} GOLD COINS REWARDED!"
                    : "50 Coin Locker Reward Already Claimed (Replay)";
                completeCoinRewardText.color = coinsAwarded > 0 ? Palette.BrassHighlight : Palette.PewterText;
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

        private void ShowFinalVictoryScreen()
        {
            SetActiveSafe(stageCompletePanel, false);
            SetActiveSafe(finalVictoryPanel, true);

            if (victoryCoinsText != null)
            {
                int coins = CoinManager.Instance != null ? CoinManager.Instance.Balance : (SaveManager.Instance != null ? SaveManager.Instance.GetCoinBalance() : 0);
                victoryCoinsText.text = $"Total Gold Coins: {coins}";
            }

            int doneCount = 0;
            for (int i = 0; i < victoryStageIcons.Length; i++)
            {
                bool done = SaveManager.Instance == null || SaveManager.Instance.IsStageCompleted(i + 1);
                if (done) doneCount++;
                if (victoryStageIcons[i] == null) continue;
                UnityEngine.UI.Image img = victoryStageIcons[i].GetComponent<UnityEngine.UI.Image>();
                if (img != null) img.color = done ? Palette.BrassAccent : Palette.SlateSurface;
            }
            if (finalVictoryPanel != null)
            {
                var vt = finalVictoryPanel.transform.Find("VictoryCard/VicTitle")?.GetComponent<TextMeshProUGUI>();
                if (vt != null) vt.text = "LEGENDARY ESCAPE!";
                var vs = finalVictoryPanel.transform.Find("VictoryCard/VicSubtitle")?.GetComponent<TextMeshProUGUI>();
                if (vs != null) vs.text = "Congratulations! You have successfully completed all 100 stages.";
            }
            if (victoryStagesText != null)
            {
                victoryStagesText.text = $"Stages Completed: {doneCount} / {SaveManager.MaxSupportedStages}   |   BADGE UNLOCKED: LEGENDARY ESCAPE BADGE";
            }

            if (victoryConfettiRoot != null)
            {
                if (confettiCoroutine != null) StopCoroutine(confettiCoroutine);
                confettiCoroutine = StartCoroutine(AnimateVictoryConfettiRoutine());
            }
        }

        private IEnumerator AnimateVictoryConfettiRoutine()
        {
            List<RectTransform> pieces = new List<RectTransform>();
            List<float> speeds = new List<float>();
            List<float> sways = new List<float>();
            Color[] confettiColors = { Palette.BrassAccent, Palette.EmeraldSuccess, Palette.BookRed, Palette.WireBlue, Palette.IvoryText };

            for (int i = victoryConfettiRoot.childCount - 1; i >= 0; i--)
            {
                Destroy(victoryConfettiRoot.GetChild(i).gameObject);
            }

            for (int i = 0; i < 36; i++)
            {
                GameObject p = new GameObject($"Confetti_{i}", typeof(RectTransform));
                p.transform.SetParent(victoryConfettiRoot, false);
                RectTransform rt = p.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(Random.Range(10f, 18f), Random.Range(16f, 26f));
                rt.anchoredPosition = new Vector2(Random.Range(-860f, 860f), Random.Range(-420f, 540f));
                UnityEngine.UI.Image img = p.AddComponent<UnityEngine.UI.Image>();
                img.color = confettiColors[i % confettiColors.Length];
                img.raycastTarget = false;
                pieces.Add(rt);
                speeds.Add(Random.Range(140f, 290f));
                sways.Add(Random.Range(1.5f, 4.0f));
            }

            float elapsed = 0f;
            while (finalVictoryPanel != null && finalVictoryPanel.activeInHierarchy)
            {
                float dt = Time.unscaledDeltaTime;
                elapsed += dt;
                for (int i = 0; i < pieces.Count; i++)
                {
                    RectTransform rt = pieces[i];
                    if (rt == null) continue;
                    Vector2 pos = rt.anchoredPosition;
                    pos.y -= speeds[i] * dt;
                    pos.x += Mathf.Sin(elapsed * sways[i] + i) * 60f * dt;
                    if (pos.y < -560f) pos.y = 560f;
                    rt.anchoredPosition = pos;
                    rt.Rotate(0f, 0f, 140f * dt);
                }
                yield return null;
            }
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

        private void EnsureToastBannerLayout()
        {
            if (toastBanner == null) return;
            var rt = toastBanner.GetComponent<RectTransform>();
            if (rt == null) return;
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            // Positioned safely below all stage top-center HUD cards (Stage 46 Loom card bottom is -171)
            rt.anchoredPosition = new Vector2(0f, -228f);
        }

        private void EnsureLanguageSelectorUI()
        {
            if (settingsPanel != null)
            {
                Transform setCard = settingsPanel.transform.Find("SettingsCard");
                if (setCard != null && setCard.Find("LanguageRow") == null)
                {
                    var cardRt = setCard.GetComponent<RectTransform>();
                    if (cardRt != null) cardRt.sizeDelta = new Vector2(680f, 560f);

                    RepositionChild(setCard, "MusicRow", new Vector2(0f, 100f));
                    RepositionChild(setCard, "SfxRow", new Vector2(0f, 24f));
                    RepositionChild(setCard, "SensRow", new Vector2(0f, -52f));
                    RepositionChild(setCard, "CloseSettings", new Vector2(0f, -220f));

                    var rowGo = new GameObject("LanguageRow", typeof(RectTransform));
                    rowGo.transform.SetParent(setCard, false);
                    var rowRt = rowGo.GetComponent<RectTransform>();
                    rowRt.anchorMin = new Vector2(0.5f, 0.5f);
                    rowRt.anchorMax = new Vector2(0.5f, 0.5f);
                    rowRt.anchoredPosition = new Vector2(0f, -130f);
                    rowRt.sizeDelta = new Vector2(560f, 64f);

                    var lblGo = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI));
                    lblGo.transform.SetParent(rowGo.transform, false);
                    var lblRt = lblGo.GetComponent<RectTransform>();
                    lblRt.anchorMin = new Vector2(0f, 0f);
                    lblRt.anchorMax = new Vector2(0.45f, 1f);
                    lblRt.offsetMin = Vector2.zero;
                    lblRt.offsetMax = Vector2.zero;
                    var lblTmp = lblGo.GetComponent<TextMeshProUGUI>();
                    lblTmp.text = "Language / மொழி";
                    lblTmp.fontSize = 22f;
                    lblTmp.color = Palette.IvoryText;
                    lblTmp.alignment = TextAlignmentOptions.Left;
                    lblTmp.raycastTarget = false;
                    localizationExcludedTexts.Add(lblTmp);

                    (langBtnEnImg, langBtnEnTxt) = CreateLangOptionButton(
                        "LangBtn_EN", rowGo.transform, "ENGLISH",
                        new Vector2(0.59f, 0.5f), new Vector2(142f, 52f),
                        () => LocalizationManager.SetLanguage(GameLanguage.English));

                    (langBtnTaImg, langBtnTaTxt) = CreateLangOptionButton(
                        "LangBtn_TA", rowGo.transform, "தமிழ்",
                        new Vector2(0.86f, 0.5f), new Vector2(142f, 52f),
                        () => LocalizationManager.SetLanguage(GameLanguage.Tamil));
                }
            }

            if (mainMenuPanel != null && mainMenuPanel.transform.Find("MainLangToggle") == null)
            {
                var pillGo = new GameObject("MainLangToggle", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
                pillGo.transform.SetParent(mainMenuPanel.transform, false);
                var pRt = pillGo.GetComponent<RectTransform>();
                pRt.anchorMin = new Vector2(1f, 1f);
                pRt.anchorMax = new Vector2(1f, 1f);
                pRt.pivot = new Vector2(0.5f, 0.5f);
                pRt.anchoredPosition = new Vector2(-120f, -56f);
                pRt.sizeDelta = new Vector2(184f, 54f);
                pillGo.GetComponent<UnityEngine.UI.Image>().color = Palette.CharcoalCard;
                var outline = pillGo.AddComponent<UnityEngine.UI.Outline>();
                outline.effectColor = Palette.BrassAccent;
                outline.effectDistance = new Vector2(2f, -2f);

                var tGo = new GameObject("Lbl", typeof(RectTransform), typeof(TextMeshProUGUI));
                tGo.transform.SetParent(pillGo.transform, false);
                var tRt = tGo.GetComponent<RectTransform>();
                tRt.anchorMin = Vector2.zero;
                tRt.anchorMax = Vector2.one;
                tRt.offsetMin = Vector2.zero;
                tRt.offsetMax = Vector2.zero;
                mainLangPillTxt = tGo.GetComponent<TextMeshProUGUI>();
                mainLangPillTxt.fontSize = 20f;
                mainLangPillTxt.fontStyle = FontStyles.Bold;
                mainLangPillTxt.color = Palette.BrassHighlight;
                mainLangPillTxt.alignment = TextAlignmentOptions.Center;
                mainLangPillTxt.raycastTarget = false;
                localizationExcludedTexts.Add(mainLangPillTxt);

                BindClick(pillGo.GetComponent<UnityEngine.UI.Button>(), LocalizationManager.ToggleLanguage);
            }

            RefreshLanguageButtonsVisual();
        }

        private (UnityEngine.UI.Image, TextMeshProUGUI) CreateLangOptionButton(
            string name, Transform parent, string label, Vector2 anchor, Vector2 size, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = size;

            var img = go.GetComponent<UnityEngine.UI.Image>();
            img.color = Palette.SlateSurface;
            var outline = go.AddComponent<UnityEngine.UI.Outline>();
            outline.effectColor = new Color(Palette.BrassAccent.r, Palette.BrassAccent.g, Palette.BrassAccent.b, 0.65f);
            outline.effectDistance = new Vector2(2f, -2f);

            var tGo = new GameObject("Lbl", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(go.transform, false);
            var tRt = tGo.GetComponent<RectTransform>();
            tRt.anchorMin = Vector2.zero;
            tRt.anchorMax = Vector2.one;
            tRt.offsetMin = Vector2.zero;
            tRt.offsetMax = Vector2.zero;
            var tmp = tGo.GetComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = 20f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = Palette.IvoryText;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.raycastTarget = false;
            localizationExcludedTexts.Add(tmp);

            BindClick(go.GetComponent<UnityEngine.UI.Button>(), onClick);
            return (img, tmp);
        }

        private static void RepositionChild(Transform parent, string childName, Vector2 pos)
        {
            Transform child = parent.Find(childName);
            if (child == null) return;
            var rt = child.GetComponent<RectTransform>();
            if (rt != null) rt.anchoredPosition = pos;
        }

        private void RefreshLanguageButtonsVisual()
        {
            bool ta = LocalizationManager.IsTamil;
            if (langBtnEnImg != null) langBtnEnImg.color = !ta ? Palette.BrassAccent : Palette.SlateSurface;
            if (langBtnEnTxt != null) langBtnEnTxt.color = !ta ? Palette.ObsidianBg : Palette.IvoryText;
            if (langBtnTaImg != null) langBtnTaImg.color = ta ? Palette.BrassAccent : Palette.SlateSurface;
            if (langBtnTaTxt != null) langBtnTaTxt.color = ta ? Palette.ObsidianBg : Palette.IvoryText;
            if (mainLangPillTxt != null) mainLangPillTxt.text = ta ? "தமிழ் / EN" : "EN / தமிழ்";
        }

        private void OnLanguageChanged()
        {
            RefreshLanguageButtonsVisual();
            ApplyLanguageToAllTexts();
            RefreshInventoryUI();
            RefreshProgressionUI();
            RefreshProfileUI();
        }

        private void ApplyLanguageToAllTexts()
        {
            bool toTamil = LocalizationManager.IsTamil;
            var texts = GetComponentsInChildren<TextMeshProUGUI>(true);
            for (int i = 0; i < texts.Length; i++)
            {
                var tmp = texts[i];
                if (tmp == null) continue;
                if (localizationExcludedTexts.Contains(tmp)) continue;
                if (tmp.GetComponentInParent<TMP_InputField>() != null) continue;

                string current = tmp.text ?? "";

                if (toTamil)
                {
                    if (!LocalizationManager.ContainsTamil(current))
                    {
                        if (!localizedOriginals.ContainsKey(tmp))
                        {
                            localizedOriginals[tmp] = new TmpOriginalState
                            {
                                text = current,
                                autoSize = tmp.enableAutoSizing,
                                fontSize = tmp.fontSize,
                                fontSizeMin = tmp.fontSizeMin,
                                fontSizeMax = tmp.fontSizeMax
                            };
                        }
                        else
                        {
                            var st = localizedOriginals[tmp];
                            st.text = current;
                            localizedOriginals[tmp] = st;
                        }

                        string translated = LocalizationManager.T(current);
                        if (translated != current)
                        {
                            if (!tmp.enableAutoSizing && tmp.fontSize > 12f)
                            {
                                tmp.enableAutoSizing = true;
                                tmp.fontSizeMin = Mathf.Min(11f, tmp.fontSize);
                                tmp.fontSizeMax = tmp.fontSize;
                            }
                            tmp.text = translated;
                        }
                    }
                }
                else
                {
                    if (localizedOriginals.TryGetValue(tmp, out TmpOriginalState orig))
                    {
                        if (tmp.text != orig.text) tmp.text = orig.text;
                        tmp.enableAutoSizing = orig.autoSize;
                        tmp.fontSize = orig.fontSize;
                        tmp.fontSizeMin = orig.fontSizeMin;
                        tmp.fontSizeMax = orig.fontSizeMax;
                    }
                }
            }
        }
    }
}
