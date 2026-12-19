using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Handles the Clue Purchase confirmation modal (100 Coins) and the Clue Reveal popup.
    /// Blocks purchases under 100 coins and guards against duplicate clicks.
    /// </summary>
    public class CluePurchaseUI : MonoBehaviour
    {
        [Header("Confirm Purchase Popup")]
        [SerializeField] private GameObject confirmPopupPanel;
        [SerializeField] private TextMeshProUGUI confirmCostText;
        [SerializeField] private TextMeshProUGUI confirmBalanceText;
        [SerializeField] private TextMeshProUGUI confirmErrorText;
        [SerializeField] private Button buyClueButton;
        [SerializeField] private Button cancelClueButton;

        [Header("Clue Revealed Popup")]
        [SerializeField] private GameObject clueResultPanel;
        [SerializeField] private TextMeshProUGUI clueResultBodyText;
        [SerializeField] private Button closeResultButton;

        private bool isWaitingClickLock;

        public bool IsConfirmOpen => confirmPopupPanel != null && confirmPopupPanel.activeSelf;
        public bool IsResultOpen => clueResultPanel != null && clueResultPanel.activeSelf;
        public string LastErrorText => confirmErrorText != null ? confirmErrorText.text : "";
        public string LastRevealedClueText => clueResultBodyText != null ? clueResultBodyText.text : "";

        public void ConfigureUI(
            GameObject confirmPanel,
            TextMeshProUGUI costText,
            TextMeshProUGUI balanceText,
            TextMeshProUGUI errorText,
            Button buyBtn,
            Button cancelBtn,
            GameObject resultPanel,
            TextMeshProUGUI resultBodyText,
            Button closeBtn)
        {
            confirmPopupPanel = confirmPanel;
            confirmCostText = costText;
            confirmBalanceText = balanceText;
            confirmErrorText = errorText;
            buyClueButton = buyBtn;
            cancelClueButton = cancelBtn;
            clueResultPanel = resultPanel;
            clueResultBodyText = resultBodyText;
            closeResultButton = closeBtn;
        }

        private void Start()
        {
            if (buyClueButton != null)
            {
                buyClueButton.onClick.RemoveAllListeners();
                buyClueButton.onClick.AddListener(() =>
                {
                    AudioManager.Instance?.PlaySfx(SfxType.UiClick);
                    ConfirmPurchase();
                });
            }

            if (cancelClueButton != null)
            {
                cancelClueButton.onClick.RemoveAllListeners();
                cancelClueButton.onClick.AddListener(() =>
                {
                    AudioManager.Instance?.PlaySfx(SfxType.UiClick);
                    CancelPurchase();
                });
            }

            if (closeResultButton != null)
            {
                closeResultButton.onClick.RemoveAllListeners();
                closeResultButton.onClick.AddListener(() =>
                {
                    AudioManager.Instance?.PlaySfx(SfxType.UiClick);
                    CloseClueResult();
                });
            }

            HideAll();
        }

        public void HideAll()
        {
            if (confirmPopupPanel != null) confirmPopupPanel.SetActive(false);
            if (clueResultPanel != null) clueResultPanel.SetActive(false);
            isWaitingClickLock = false;
        }

        public void OpenConfirmation()
        {
            if (confirmPopupPanel == null) return;
            isWaitingClickLock = false;

            if (clueResultPanel != null) clueResultPanel.SetActive(false);
            confirmPopupPanel.SetActive(true);

            int balance = CoinManager.Instance != null
                ? CoinManager.Instance.Balance
                : (SaveManager.Instance != null ? SaveManager.Instance.GetCoinBalance() : 0);

            if (confirmCostText != null) confirmCostText.text = LocalizationManager.T($"Cost: {CoinManager.ClueCostCoins} Coins");
            if (confirmBalanceText != null) confirmBalanceText.text = LocalizationManager.T($"Your Balance: {balance} Coins");

            if (confirmErrorText != null)
            {
                if (balance < CoinManager.ClueCostCoins)
                {
                    confirmErrorText.text = LocalizationManager.T(ClueManager.InsufficientCoinsMessage);
                    confirmErrorText.color = Palette.CrimsonAlert;
                }
                else
                {
                    confirmErrorText.text = "";
                }
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetState(GameState.ClueModal);
            }
        }

        public bool ConfirmPurchase()
        {
            if (isWaitingClickLock) return false;
            isWaitingClickLock = true;

            try
            {
                int stageId = StageManager.Instance != null && StageManager.Instance.Config != null
                    ? StageManager.Instance.Config.stageNumber
                    : (GameManager.Instance != null ? GameManager.Instance.CurrentStageNumber : 1);

                ClueManager cm = ClueManager.Instance;
                if (cm == null)
                {
                    ShowError(ClueManager.InsufficientCoinsMessage);
                    return false;
                }

                if (!cm.OnCluePurchasedRequest(stageId, out string clueText, out string errorMsg))
                {
                    ShowError(string.IsNullOrEmpty(errorMsg) ? ClueManager.InsufficientCoinsMessage : errorMsg);
                    UIManager.Instance?.ShowToast(ClueManager.InsufficientCoinsMessage, true, 3.0f);
                    return false;
                }

                if (confirmPopupPanel != null) confirmPopupPanel.SetActive(false);
                if (clueResultPanel != null) clueResultPanel.SetActive(true);
                if (clueResultBodyText != null) clueResultBodyText.text = LocalizationManager.T(clueText);

                if (GameManager.Instance != null)
                {
                    GameManager.Instance.SetState(GameState.ClueModal);
                }
                return true;
            }
            finally
            {
                isWaitingClickLock = false;
            }
        }

        public void CancelPurchase()
        {
            if (confirmPopupPanel != null) confirmPopupPanel.SetActive(false);
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.ClueModal)
            {
                GameManager.Instance.SetState(GameState.Playing);
            }
        }

        public void CloseClueResult()
        {
            if (clueResultPanel != null) clueResultPanel.SetActive(false);
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.ClueModal)
            {
                GameManager.Instance.SetState(GameState.Playing);
            }
        }

        private void ShowError(string message)
        {
            if (confirmErrorText != null)
            {
                confirmErrorText.text = LocalizationManager.T(message);
                confirmErrorText.color = Palette.CrimsonAlert;
            }
        }
    }
}
