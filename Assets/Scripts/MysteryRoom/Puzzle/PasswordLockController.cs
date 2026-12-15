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
        [SerializeField] private LockerController parentLocker;
        [SerializeField] private TextMeshPro worldDisplayText;

        private bool isUnlocked;

        public string ExpectedPassword => expectedPassword;
        public string DisplayMask => displayMask;
        public bool IsUnlocked => isUnlocked;

        public override string ActionLabel => isUnlocked ? "Unlocked" : "Enter Password";

        public void ConfigurePasswordLock(string password, string mask, LockerController locker, TextMeshPro worldLabel)
        {
            expectedPassword = password;
            displayMask = mask;
            parentLocker = locker;
            worldDisplayText = worldLabel;
            objectName = "Password Keypad";
            actionLabel = "Enter Password";
            canInspect = false;
            maxInteractDistance = 3.2f;
            RefreshWorldDisplay(false);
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

            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetState(GameState.Keypad);
            }
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(SfxType.Inspect);
            UIManager.Instance?.ShowKeypadPanel(this);
        }

        public bool SubmitPassword(string enteredCode, out string feedbackMessage)
        {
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
                feedbackMessage = "Access Granted! Unlocking locker...";
                if (GameManager.Instance != null) GameManager.Instance.SetState(GameState.Playing);
                if (parentLocker != null) parentLocker.NotifyPasswordUnlocked();
                return true;
            }

            AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
            feedbackMessage = "Incorrect Password! Check the clue near the cup.";
            return false;
        }

        private void RefreshWorldDisplay(bool unlocked)
        {
            if (worldDisplayText == null) return;
            if (unlocked)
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
