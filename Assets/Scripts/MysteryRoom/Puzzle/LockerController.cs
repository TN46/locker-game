using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Coordinates locker unlocking across SingleKey, Password, and TwoKeys modes.
    /// Never opens until all required conditions are satisfied.
    /// </summary>
    public class LockerController : InteractiveObject
    {
        [Header("Locker Setup")]
        [SerializeField] private PuzzleType puzzleMode = PuzzleType.SingleKey;
        [SerializeField] private Transform doorPivot;
        [SerializeField] private float openAngleY = -108f;
        [SerializeField] private float openDuration = 1.05f;
        [SerializeField] private List<KeyholeController> keyholes = new List<KeyholeController>();
        [SerializeField] private PasswordLockController passwordLock;
        [SerializeField] private bool externalMechanismLock;
        [SerializeField] private string externalLockMessage = "Complete the room mechanism first to unlock this locker!";
        [SerializeField] private bool requireFinalPasswordAfterKeys;
        [SerializeField] private Renderer[] keyholeIndicators;
        [SerializeField] private Transform secretExitDoor;

        private bool isUnlocked;
        private bool isOpen;
        private bool externalMechanismSolved;

        public bool IsUnlocked => isUnlocked;
        public bool IsOpen => isOpen;
        public bool IsExternalMechanismSolved => externalMechanismSolved;
        public override string ActionLabel => isOpen ? "Locker Open" : (externalMechanismLock ? (externalMechanismSolved ? "Open Unlocked Locker" : "Locked (Mechanism)") : (puzzleMode == PuzzleType.Password ? "Enter Password" : "Inspect Locker"));

        public event Action OnLockerOpened;

        public void ConfigureLocker(PuzzleType mode, Transform pivot, List<KeyholeController> holeList, PasswordLockController passCtrl)
        {
            puzzleMode = mode;
            doorPivot = pivot;
            keyholes = holeList ?? new List<KeyholeController>();
            passwordLock = passCtrl;
            objectName = "Mystery Locker";
            canInspect = false;
            maxInteractDistance = 3.4f;
        }

        public void ConfigureExternalLock(string lockedMsg)
        {
            externalMechanismLock = true;
            externalMechanismSolved = false;
            if (!string.IsNullOrEmpty(lockedMsg)) externalLockMessage = lockedMsg;
        }

        public void ConfigurePostKeyCombination(bool required, Transform exitDoor = null, Renderer[] indicators = null)
        {
            requireFinalPasswordAfterKeys = required;
            secretExitDoor = exitDoor;
            keyholeIndicators = indicators;
        }

        public void RefreshKeyholeIndicator(string keyholeId, bool unlocked)
        {
            if (keyholeIndicators == null) return;
            for (int i = 0; i < keyholes.Count && i < keyholeIndicators.Length; i++)
            {
                if (keyholes[i] != null && keyholes[i].KeyholeId == keyholeId && keyholeIndicators[i] != null)
                {
                    Material m = Application.isPlaying ? keyholeIndicators[i].material : keyholeIndicators[i].sharedMaterial;
                    m.color = unlocked ? Palette.EmeraldSuccess : Palette.DangerRed;
                }
            }
        }

        public void SetExternalMechanismSolved(bool solved)
        {
            externalMechanismSolved = solved;
        }

        public override void Interact(InteractionManager manager)
        {
            if (isOpen)
            {
                UIManager.Instance?.ShowToast("The locker is open!", false);
                return;
            }

            if (externalMechanismLock)
            {
                if (!externalMechanismSolved)
                {
                    AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                    UIManager.Instance?.ShowToast(externalLockMessage, true);
                    return;
                }
                UnlockAndOpen();
                return;
            }

            if (puzzleMode == PuzzleType.Password && passwordLock != null)
            {
                passwordLock.Interact(manager);
                return;
            }

            int remaining = CountLockedKeyholes();
            AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
            if (puzzleMode == PuzzleType.TwoKeys)
            {
                UIManager.Instance?.ShowToast($"Locked! {remaining} keyhole(s) still need their matching key.", true);
            }
            else
            {
                UIManager.Instance?.ShowToast("Locked! Aim at the top keyhole with the matching key selected.", true);
            }
        }

        public void NotifyKeyholeUnlocked(KeyholeController keyhole)
        {
            if (isOpen) return;

            int remaining = CountLockedKeyholes();
            if (remaining == 0 && keyholes.Count > 0)
            {
                if (requireFinalPasswordAfterKeys && passwordLock != null && !passwordLock.IsUnlocked)
                {
                    passwordLock.SetKeypadEnabled(true);
                    AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                    UIManager.Instance?.ShowToast("All keys inserted! Final Master Combination panel ACTIVATED!", false, 3.6f);
                    return;
                }
                UnlockAndOpen();
            }
            else if (remaining > 0)
            {
                UIManager.Instance?.ShowToast($"{keyhole.ObjectName} unlocked! {remaining} keyhole(s) remaining.", false);
            }
        }

        public void NotifyPasswordUnlocked()
        {
            if (isOpen) return;
            if (requireFinalPasswordAfterKeys && CountLockedKeyholes() > 0)
            {
                UIManager.Instance?.ShowToast($"Insert all {keyholes.Count} required keys before entering the final combination!", true);
                return;
            }
            if (passwordLock != null && passwordLock.IsUnlocked)
            {
                UnlockAndOpen();
            }
        }

        private int CountLockedKeyholes()
        {
            int count = 0;
            for (int i = 0; i < keyholes.Count; i++)
            {
                if (keyholes[i] != null && !keyholes[i].IsUnlocked) count++;
            }
            return count;
        }

        private void UnlockAndOpen()
        {
            if (isUnlocked) return;
            isUnlocked = true;
            StartCoroutine(OpenDoorRoutine());
        }

        private IEnumerator OpenDoorRoutine()
        {
            isOpen = true;
            AudioManager.Instance?.PlaySfx(SfxType.LockerUnlock);

            if (doorPivot != null)
            {
                Quaternion startRot = doorPivot.localRotation;
                Quaternion endRot = startRot * Quaternion.Euler(0f, openAngleY, 0f);
                float t = 0f;
                while (t < openDuration)
                {
                    t += Time.deltaTime;
                    float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / openDuration));
                    doorPivot.localRotation = Quaternion.Slerp(startRot, endRot, u);
                    yield return null;
                }
                doorPivot.localRotation = endRot;
            }

            if (secretExitDoor != null)
            {
                secretExitDoor.localPosition += new Vector3(1.6f, 0f, 0f);
            }

            OnLockerOpened?.Invoke();
        }
    }
}
