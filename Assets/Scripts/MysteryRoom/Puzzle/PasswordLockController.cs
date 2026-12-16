using TMPro;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Controls Stage 2's digital/mechanical password locker (displays "123_56", accepts manual input "123456").
    /// </summary>
    public class PasswordLockController : InteractiveObject
    {
        [Header("Password Configuration")]
        [SerializeField] private string expectedPassword = "123456";
        [SerializeField] private string displayMask = "123_56";
        [SerializeField] private string promptLabel = "Locker Clue: 123_56";
        [SerializeField] private string wrongPasswordMessage = "Incorrect Password! Check the clue near the cup.";
        [SerializeField] private string lockedPowerMessage = "Power is OFF! Activate power first.";
        [SerializeField] private bool isPowerEnabled = true;
        [SerializeField] private LockerController parentLocker;
        [SerializeField] private TextMeshPro worldDisplayText;

        private bool isUnlocked;

        public event System.Action OnPasswordUnlocked;
        [SerializeField] private string successMessage = "Access Granted! Unlocking locker...";

        public string ExpectedPassword => expectedPassword;
        public string DisplayMask => displayMask;
        public string PromptLabel => promptLabel;
        public bool IsPowerEnabled => isPowerEnabled;
        public bool IsUnlocked => isUnlocked;

        public override string ActionLabel => isUnlocked ? "Unlocked" : (isPowerEnabled ? "Enter Password" : "Keypad Offline");

        public void ConfigurePasswordLock(string password, string mask, LockerController locker, TextMeshPro worldLabel,
            string customPrompt = null, string customWrongMsg = null, bool startPowered = true, string offlineMsg = null)
        {
            expectedPassword = password;
            displayMask = mask;
            parentLocker = locker;
            worldDisplayText = worldLabel;
            promptLabel = string.IsNullOrEmpty(customPrompt) ? $"Locker Clue: {mask}" : customPrompt;
            wrongPasswordMessage = string.IsNullOrEmpty(customWrongMsg) ? "Incorrect Password. Try Again." : customWrongMsg;
            if (!string.IsNullOrEmpty(offlineMsg)) lockedPowerMessage = offlineMsg;
            isPowerEnabled = startPowered;
            objectName = "Password Keypad";
            actionLabel = "Enter Password";
            canInspect = false;
            maxInteractDistance = 3.2f;
            RefreshWorldDisplay(false);
        }

        public void SetKeypadEnabled(bool enabled)
        {
            isPowerEnabled = enabled;
            RefreshWorldDisplay(isUnlocked);
        }

        private void Start()
        {
            RefreshWorldDisplay(isUnlocked);
        }

        public override void Interact(InteractionManager manager)
        {
            if (isUnlocked)
            {
                UIManager.Instance?.ShowToast("The locker is already unlocked.", false);
                return;
            }
            if (!isPowerEnabled)
            {
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                UIManager.Instance?.ShowToast(lockedPowerMessage, true);
                return;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetState(GameState.Keypad);
            }
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(SfxType.Inspect);
            UIManager.Instance?.ShowKeypadPanel(this);
        }

        public bool SubmitPassword(string enteredCode, out string feedbackMessage)
        {
            if (!isPowerEnabled)
            {
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                feedbackMessage = lockedPowerMessage;
                return false;
            }
            if (isUnlocked)
            {
                feedbackMessage = "Already unlocked.";
                return true;
            }

            if (string.IsNullOrEmpty(enteredCode) || enteredCode.Length < expectedPassword.Length)
            {
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                feedbackMessage = $"Enter all {expectedPassword.Length} digits.";
                return false;
            }

            if (enteredCode == expectedPassword)
            {
                isUnlocked = true;
                RefreshWorldDisplay(true);
                AudioManager.Instance?.PlaySfx(SfxType.LockerUnlock);
                feedbackMessage = string.IsNullOrEmpty(successMessage) ? "ACCESS GRANTED." : successMessage;
                if (GameManager.Instance != null) GameManager.Instance.SetState(GameState.Playing);
                OnPasswordUnlocked?.Invoke();
                if (parentLocker != null) parentLocker.NotifyPasswordUnlocked();
                return true;
            }

            AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
            feedbackMessage = wrongPasswordMessage;
            return false;
        }

        public void SetCustomSuccessMessage(string msg)
        {
            successMessage = msg;
        }

        private void RefreshWorldDisplay(bool unlocked)
        {
            if (worldDisplayText == null) return;
            if (!isPowerEnabled)
            {
                worldDisplayText.text = "OFFLINE";
                worldDisplayText.color = Palette.CrimsonAlert;
            }
            else if (unlocked)
            {
                worldDisplayText.text = expectedPassword;
                worldDisplayText.color = Palette.EmeraldSuccess;
            }
            else
            {
                worldDisplayText.text = displayMask;
                worldDisplayText.color = Palette.BrassHighlight;
            }
        }
    }
}
