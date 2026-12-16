using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MysteryRoomPuzzle.Tests
{
    public class Stages5To10PlayModeTests
    {
        private static IEnumerator LoadAndVerifyMaterials(string sceneName)
        {
            AsyncOperation load = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            while (!load.isDone) yield return null;
            yield return null;
            yield return null;

            foreach (Renderer r in Object.FindObjectsByType<Renderer>())
            {
                foreach (Material m in r.sharedMaterials)
                {
                    Assert.IsNotNull(m, $"Null material on {r.gameObject.name} in {sceneName}");
                    Assert.AreNotEqual("Default-Material", m.name, $"Default-Material on {r.gameObject.name} in {sceneName}");
                }
            }
        }

        [UnityTest]
        public IEnumerator Stage5_ClockSecret0835_Passes()
        {
            yield return LoadAndVerifyMaterials("Stage5_Room");

            WallClockController clock = Object.FindAnyObjectByType<WallClockController>();
            PasswordLockController pass = Object.FindAnyObjectByType<PasswordLockController>();
            LockerController locker = Object.FindAnyObjectByType<LockerController>();
            StageManager stage = StageManager.Instance;

            Assert.IsNotNull(clock);
            Assert.AreEqual("08:35", clock.DisplayedTime);
            Assert.IsFalse(pass.SubmitPassword("1234", out string wrongMsg));
            Assert.AreEqual("Incorrect Password. Try Again.", wrongMsg);
            Assert.IsFalse(locker.IsOpen);

            Assert.IsTrue(pass.SubmitPassword("0835", out _));
            float t = 4f;
            while (!stage.IsStageCompleted && t > 0f) { t -= Time.unscaledDeltaTime; yield return null; }

            Assert.IsTrue(locker.IsOpen);
            Assert.IsTrue(stage.IsStageCompleted);
            Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(6));
        }

        [UnityTest]
        public IEnumerator Stage6_TurnFanDropKeyUnlock_Passes()
        {
            yield return LoadAndVerifyMaterials("Stage6_Room");

            CeilingFanSpinner fan = Object.FindAnyObjectByType<CeilingFanSpinner>();
            FanSwitchController fanSwitch = Object.FindAnyObjectByType<FanSwitchController>();
            DroppingKeyController dropper = Object.FindAnyObjectByType<DroppingKeyController>();
            KeyItem key = Object.FindAnyObjectByType<KeyItem>();
            KeyholeController keyhole = Object.FindAnyObjectByType<KeyholeController>();
            LockerController locker = Object.FindAnyObjectByType<LockerController>();
            InteractionManager interaction = InteractionManager.Instance;
            InventoryManager inventory = InventoryManager.Instance;
            StageManager stage = StageManager.Instance;

            inventory.ClearInventory();
            Assert.IsFalse(fan.IsRunning, "Fan must start OFF");
            Assert.IsFalse(dropper.HasDropped, "Key must not drop before switch ON");
            Assert.IsFalse(key.IsRevealed, "Key must not be revealed before switch ON");

            // Cannot collect key or open locker before fan ON
            key.Interact(interaction);
            keyhole.Interact(interaction);
            Assert.AreEqual(0, inventory.CollectedKeys.Count);
            Assert.IsFalse(locker.IsOpen);

            // Switch ON fan -> wait for key drop
            fanSwitch.Interact(interaction);
            Assert.IsTrue(fan.IsRunning, "Fan should turn ON");

            float dropWait = 2.5f;
            while ((!dropper.HasDropped || !key.IsRevealed) && dropWait > 0f)
            {
                dropWait -= Time.unscaledDeltaTime;
                yield return null;
            }
            yield return new WaitForSeconds(0.9f);
            Assert.IsTrue(dropper.HasDropped, "Key should drop once fan starts");
            Assert.IsTrue(key.IsRevealed, "Key should be revealed on table");

            // Drop happens only once
            dropper.TriggerDropOnce();

            // Manually collect key & unlock
            key.Interact(interaction);
            Assert.IsTrue(inventory.HasKey("key_stage6_fan"));
            keyhole.Interact(interaction);

            float t = 4f;
            while (!stage.IsStageCompleted && t > 0f) { t -= Time.unscaledDeltaTime; yield return null; }

            Assert.IsTrue(locker.IsOpen);
            Assert.IsTrue(stage.IsStageCompleted);
            Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(7));
        }

        [UnityTest]
        public IEnumerator Stage7_BookOrder9247_Passes()
        {
            yield return LoadAndVerifyMaterials("Stage7_Room");

            var books = new Dictionary<string, int>();
            foreach (var b in Object.FindObjectsByType<NumberedBook>()) books[b.BookColorName] = b.BookNumber;
            Assert.AreEqual(4, books["Red"]);
            Assert.AreEqual(7, books["Blue"]);
            Assert.AreEqual(2, books["Green"]);
            Assert.AreEqual(9, books["Yellow"]);

            ClueObject clue = Object.FindAnyObjectByType<ClueObject>();
            Assert.IsTrue(clue.InspectDescription.Contains("Yellow → Red → Green → Blue"));

            PasswordLockController pass = Object.FindAnyObjectByType<PasswordLockController>();
            LockerController locker = Object.FindAnyObjectByType<LockerController>();
            StageManager stage = StageManager.Instance;

            Assert.IsFalse(pass.SubmitPassword("1234", out string wrongMsg));
            Assert.AreEqual("Wrong Password. Try Again.", wrongMsg);
            Assert.IsFalse(locker.IsOpen);

            Assert.IsTrue(pass.SubmitPassword("9247", out _));
            float t = 4f;
            while (!stage.IsStageCompleted && t > 0f) { t -= Time.unscaledDeltaTime; yield return null; }

            Assert.IsTrue(locker.IsOpen);
            Assert.IsTrue(stage.IsStageCompleted);
            Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(8));
        }

        [UnityTest]
        public IEnumerator Stage8_MirrorReversed5831_Passes()
        {
            yield return LoadAndVerifyMaterials("Stage8_Room");

            WallMirrorController mirror = Object.FindAnyObjectByType<WallMirrorController>();
            Assert.IsNotNull(mirror);
            Assert.AreEqual("1385", mirror.ReversedClue);

            PasswordLockController pass = Object.FindAnyObjectByType<PasswordLockController>();
            LockerController locker = Object.FindAnyObjectByType<LockerController>();
            StageManager stage = StageManager.Instance;

            Assert.IsFalse(pass.SubmitPassword("1385", out string wrongMsg));
            Assert.AreEqual("Incorrect Password. Try Again.", wrongMsg);
            Assert.IsFalse(locker.IsOpen);

            Assert.IsTrue(pass.SubmitPassword("5831", out _));
            float t = 4f;
            while (!stage.IsStageCompleted && t > 0f) { t -= Time.unscaledDeltaTime; yield return null; }

            Assert.IsTrue(locker.IsOpen);
            Assert.IsTrue(stage.IsStageCompleted);
            Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(9));
        }

        [UnityTest]
        public IEnumerator Stage9_WireSequenceAndCode2468_Passes()
        {
            yield return LoadAndVerifyMaterials("Stage9_Room");

            WirePuzzleController wirePuzzle = Object.FindAnyObjectByType<WirePuzzleController>();
            PasswordLockController pass = Object.FindAnyObjectByType<PasswordLockController>();
            LockerController locker = Object.FindAnyObjectByType<LockerController>();
            StageManager stage = StageManager.Instance;

            // Keypad must be disabled before wires connected
            Assert.IsFalse(pass.IsPowerEnabled, "Keypad must start disabled before wire puzzle");
            Assert.IsFalse(pass.SubmitPassword("2468", out _), "Disabled keypad must reject even correct password");

            // Wrong wire order rejected
            Assert.IsFalse(wirePuzzle.TryConnectWire("Red", out string badFeedback, out bool wrongOrder));
            Assert.IsTrue(wrongOrder);
            Assert.AreEqual("Wrong Connection! Try Again.", badFeedback);
            Assert.IsFalse(wirePuzzle.IsPowerActivated);

            wirePuzzle.ResetConnections();
            Assert.IsTrue(wirePuzzle.TryConnectWire("Green", out _, out _));
            Assert.IsTrue(wirePuzzle.TryConnectWire("Red", out _, out _));
            Assert.IsTrue(wirePuzzle.TryConnectWire("Blue", out string okMsg, out _));
            Assert.AreEqual("POWER ACTIVATED!", okMsg);
            Assert.IsTrue(wirePuzzle.IsPowerActivated);
            Assert.IsTrue(pass.IsPowerEnabled);

            Assert.IsFalse(pass.SubmitPassword("1111", out string wrongPassMsg));
            Assert.AreEqual("Wrong Password. Try Again.", wrongPassMsg);

            Assert.IsTrue(pass.SubmitPassword("2468", out _));
            float t = 4f;
            while (!stage.IsStageCompleted && t > 0f) { t -= Time.unscaledDeltaTime; yield return null; }

            Assert.IsTrue(locker.IsOpen);
            Assert.IsTrue(stage.IsStageCompleted);
            Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(10));
        }

        [UnityTest]
        public IEnumerator Stage10_MatchboxCandleIceMeltFinalVictory_Passes()
        {
            yield return LoadAndVerifyMaterials("Stage10_Room");

            CandleController candle = Object.FindAnyObjectByType<CandleController>();
            IceBlockController ice = Object.FindAnyObjectByType<IceBlockController>();
            KeyholeController keyhole = Object.FindAnyObjectByType<KeyholeController>();
            LockerController locker = Object.FindAnyObjectByType<LockerController>();
            InteractionManager interaction = InteractionManager.Instance;
            InventoryManager inventory = InventoryManager.Instance;
            StageManager stage = StageManager.Instance;

            KeyItem matchbox = null;
            KeyItem goldenKey = null;
            foreach (var k in Object.FindObjectsByType<KeyItem>())
            {
                if (k.KeyId == CandleController.MatchboxItemId) matchbox = k;
                else if (k.KeyId == "key_stage10_final") goldenKey = k;
            }
            Assert.IsNotNull(matchbox, "Matchbox missing");
            Assert.IsNotNull(goldenKey, "Final Golden Key missing");

            inventory.ClearInventory();

            // 1. Candle cannot light without matchbox; ice cannot melt; key cannot be collected
            candle.Interact(interaction);
            Assert.IsFalse(candle.IsLit, "Candle must NOT light without matchbox");
            ice.Interact(interaction);
            Assert.IsFalse(ice.IsMelting || ice.IsMelted, "Ice must NOT melt without lit candle");
            goldenKey.Interact(interaction);
            Assert.IsFalse(inventory.HasKey("key_stage10_final"), "Key must NOT be collectible before ice melts");

            // 2. Collect matchbox, light candle, pick up candle
            matchbox.Interact(interaction);
            Assert.IsTrue(inventory.HasKey(CandleController.MatchboxItemId));
            candle.Interact(interaction);
            Assert.IsTrue(candle.IsLit, "Candle should light with matchbox");
            candle.Interact(interaction);
            Assert.IsTrue(candle.IsCarried, "Candle should be carried");

            // 3. Bring lit candle close to IceBlock -> triggers melt
            Camera.main.transform.position = ice.transform.position + new Vector3(0f, 0.4f, -0.9f);
            yield return null;
            yield return null;
            Assert.IsTrue(ice.IsMelting || ice.IsMelted, "Ice should begin melting when lit candle is close");

            float meltWait = 4.0f;
            while (!ice.IsMelted && meltWait > 0f) { meltWait -= Time.unscaledDeltaTime; yield return null; }
            Assert.IsTrue(ice.IsMelted, "Ice failed to finish melting");
            Assert.IsTrue(goldenKey.IsRevealed, "Golden key should be revealed after ice melts");

            // 4. Collect Golden Key & unlock Final Locker
            goldenKey.Interact(interaction);
            Assert.IsTrue(inventory.HasKey("key_stage10_final"));
            keyhole.Interact(interaction);

            float t = 4.5f;
            while (!stage.IsStageCompleted && t > 0f) { t -= Time.unscaledDeltaTime; yield return null; }
            yield return new WaitForSeconds(1.1f);

            Assert.IsTrue(locker.IsOpen, "Final locker did not open");
            Assert.IsTrue(stage.IsStageCompleted, "Stage 10 did not complete");
            Assert.IsTrue(SaveManager.Instance.IsStageCompleted(10), "Stage 10 completion not saved");
            Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(11), "Stage 11 should unlock after Stage 10 completion");
            Assert.IsNotNull(GameObject.Find("StageCompletePanel"), "Stage 10 Completion Screen should be active!");
        }
    }
}
