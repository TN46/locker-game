using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MysteryRoomPuzzle.Tests
{
    public class Stage2PlayModeTests
    {
        [UnityTest]
        public IEnumerator Stage2_PasswordClueAndVaultUnlock_Passes()
        {
            AsyncOperation load = SceneManager.LoadSceneAsync("Stage2_Room", LoadSceneMode.Single);
            while (!load.isDone) yield return null;
            yield return null;
            yield return null;

            // Verify zero Default-Material renderers
            foreach (Renderer r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                foreach (Material m in r.sharedMaterials)
                {
                    Assert.IsNotNull(m, $"Null material on {r.gameObject.name}");
                    Assert.AreNotEqual("Default-Material", m.name, $"Default-Material found on {r.gameObject.name}");
                }
            }

            LockerController locker = Object.FindFirstObjectByType<LockerController>();
            PasswordLockController passLock = Object.FindFirstObjectByType<PasswordLockController>();
            ClueObject clue = Object.FindFirstObjectByType<ClueObject>();
            InteractionManager interaction = InteractionManager.Instance;
            StageManager stage = StageManager.Instance;

            Assert.IsNotNull(locker, "Stage 2 LockerController missing");
            Assert.IsNotNull(passLock, "Stage 2 PasswordLockController missing");
            Assert.IsNotNull(clue, "Stage 2 ClueObject near cup missing");
            Assert.IsNotNull(stage, "Stage 2 StageManager missing");

            Assert.IsFalse(locker.IsOpen, "Stage 2 locker must start closed");
            Assert.AreEqual("123_56", passLock.DisplayMask, "Locker must display 123_56");
            Assert.IsTrue(clue.InspectDescription.Contains("4"), "Clue must indicate missing digit 4");

            // Raycast check to CeramicCup, ClueNote, and KeypadUnit
            GameObject cupGo = GameObject.Find("CeramicCup");
            Assert.IsNotNull(cupGo, "CeramicCup missing");
            Assert.IsNotNull(cupGo.GetComponent<InteractiveObject>(), "CeramicCup InteractiveObject missing");

            Vector3 kpCenter = passLock.GetComponentInChildren<Collider>().bounds.center;
            Vector3 kpRayOrigin = kpCenter + passLock.transform.forward * 1.2f;
            Assert.IsTrue(Physics.Raycast(kpRayOrigin, (kpCenter - kpRayOrigin).normalized, out RaycastHit kpHit, 2.5f), "Raycast to Stage 2 KeypadUnit missed");
            Assert.IsNotNull(kpHit.collider.GetComponentInParent<PasswordLockController>(), "Raycast to Stage 2 locker front was blocked before hitting PasswordLockController");

            // Open keypad UI and test wrong passwords
            passLock.Interact(interaction);
            Assert.AreEqual(GameState.Keypad, GameManager.Instance.CurrentState);
            Assert.IsFalse(passLock.SubmitPassword("123056", out _), "Wrong password should fail");
            Assert.IsFalse(passLock.SubmitPassword("123", out _), "Incomplete password should fail");
            Assert.IsFalse(locker.IsOpen, "Locker must stay closed on wrong password");

            // Enter manual correct password 123456
            Assert.IsTrue(passLock.SubmitPassword("123456", out _), "Correct password 123456 should succeed");

            float timeout = 4.0f;
            while (!stage.IsStageCompleted && timeout > 0f)
            {
                timeout -= Time.unscaledDeltaTime;
                yield return null;
            }

            Assert.IsTrue(passLock.IsUnlocked, "PasswordLock did not unlock");
            Assert.IsTrue(locker.IsOpen, "Stage 2 locker did not open");
            Assert.IsTrue(stage.IsStageCompleted, "Stage 2 did not complete");
            Assert.IsTrue(SaveManager.Instance.IsStageCompleted(2), "Stage 2 completion not saved");
            Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(3), "Stage 3 was not unlocked");
        }
    }
}
