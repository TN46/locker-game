using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MysteryRoomPuzzle.Tests
{
    public class Stage3PlayModeTests
    {
        [UnityTest]
        public IEnumerator Stage3_TwoKeyStrictMappingAndCompletion_Passes()
        {
            AsyncOperation load = SceneManager.LoadSceneAsync("Stage3_Room", LoadSceneMode.Single);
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
            CeilingFanSpinner fan = Object.FindFirstObjectByType<CeilingFanSpinner>();
            InteractionManager interaction = InteractionManager.Instance;
            InventoryManager inventory = InventoryManager.Instance;
            StageManager stage = StageManager.Instance;

            Assert.IsNotNull(locker, "Stage 3 LockerController missing");
            Assert.IsNotNull(fan, "Stage 3 CeilingFanSpinner missing");
            Assert.IsNotNull(GameObject.Find("Bookshelf"), "Stage 3 Bookshelf missing");
            Assert.IsNotNull(stage, "Stage 3 StageManager missing");

            KeyholeController topKh = null;
            KeyholeController botKh = null;
            foreach (var kh in Object.FindObjectsByType<KeyholeController>(FindObjectsSortMode.None))
            {
                if (kh.KeyholeId == "top_keyhole") topKh = kh;
                else if (kh.KeyholeId == "bottom_keyhole") botKh = kh;
            }
            Assert.IsNotNull(topKh, "TopKeyhole missing");
            Assert.IsNotNull(botKh, "BottomKeyhole missing");

            KeyItem fanKey = null;
            KeyItem shelfKey = null;
            foreach (var k in Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None))
            {
                if (k.KeyId == "key_stage3_fan") fanKey = k;
                else if (k.KeyId == "key_stage3_bookshelf") shelfKey = k;
            }
            Assert.IsNotNull(fanKey, "Fan Key missing");
            Assert.IsNotNull(shelfKey, "Bookshelf Key missing");

            // Raycast check to FanKey (from below), TopKeyhole, and BottomKeyhole
            Vector3 fanKeyCenter = fanKey.GetComponentInChildren<Collider>().bounds.center;
            Vector3 fanRayOrigin = new Vector3(0.35f, 1.56f, 0.35f);
            Assert.IsTrue(Physics.Raycast(fanRayOrigin, (fanKeyCenter - fanRayOrigin).normalized, out RaycastHit fanHit, 4.0f), "Raycast from floor to Fan Key missed");
            Assert.IsNotNull(fanHit.collider.GetComponentInParent<KeyItem>(), $"Raycast to Fan Key hit {fanHit.collider.name} instead");

            Vector3 topCenter = topKh.GetComponentInChildren<Collider>().bounds.center;
            Vector3 topOrigin = topCenter + topKh.transform.forward * 1.2f;
            Assert.IsTrue(Physics.Raycast(topOrigin, (topCenter - topOrigin).normalized, out RaycastHit topHit, 2.5f), "Raycast to TopKeyhole missed");
            Assert.AreEqual("top_keyhole", topHit.collider.GetComponentInParent<KeyholeController>()?.KeyholeId, "TopKeyhole raycast blocked");

            Vector3 botCenter = botKh.GetComponentInChildren<Collider>().bounds.center;
            Vector3 botOrigin = botCenter + botKh.transform.forward * 1.2f;
            Assert.IsTrue(Physics.Raycast(botOrigin, (botCenter - botOrigin).normalized, out RaycastHit botHit, 2.5f), "Raycast to BottomKeyhole missed");
            Assert.AreEqual("bottom_keyhole", botHit.collider.GetComponentInParent<KeyholeController>()?.KeyholeId, "BottomKeyhole raycast blocked");

            // Collect both keys independently
            inventory.ClearInventory();
            fanKey.Interact(interaction);
            shelfKey.Interact(interaction);
            Assert.AreEqual(2, inventory.CollectedKeys.Count, "Both Stage 3 keys should be in inventory");

            // Wrong mapping 1: Bookshelf key -> TOP keyhole MUST FAIL
            inventory.SelectKey("key_stage3_bookshelf");
            topKh.Interact(interaction);
            Assert.IsFalse(topKh.IsUnlocked, "Bookshelf key must NOT unlock TOP keyhole");
            Assert.IsFalse(locker.IsOpen, "Locker must stay closed");

            // Wrong mapping 2: Fan key -> BOTTOM keyhole MUST FAIL
            inventory.SelectKey("key_stage3_fan");
            botKh.Interact(interaction);
            Assert.IsFalse(botKh.IsUnlocked, "Fan key must NOT unlock BOTTOM keyhole");
            Assert.IsFalse(locker.IsOpen, "Locker must stay closed");

            // Correct mapping 1: Fan key -> TOP keyhole (locker MUST remain closed until BOTH unlocked)
            inventory.SelectKey("key_stage3_fan");
            topKh.Interact(interaction);
            float wait1 = 1.2f;
            while (!topKh.IsUnlocked && wait1 > 0f) { wait1 -= Time.unscaledDeltaTime; yield return null; }
            Assert.IsTrue(topKh.IsUnlocked, "Fan key should unlock TOP keyhole");
            Assert.IsFalse(locker.IsOpen, "Locker MUST stay closed when only 1 of 2 keyholes is unlocked");

            // Correct mapping 2: Bookshelf key -> BOTTOM keyhole
            inventory.SelectKey("key_stage3_bookshelf");
            botKh.Interact(interaction);
            float timeout = 4.0f;
            while (!stage.IsStageCompleted && timeout > 0f)
            {
                timeout -= Time.unscaledDeltaTime;
                yield return null;
            }

            Assert.IsTrue(botKh.IsUnlocked, "Bookshelf key should unlock BOTTOM keyhole");
            Assert.IsTrue(locker.IsOpen, "Stage 3 locker did not open after both keys inserted");
            Assert.IsTrue(stage.IsStageCompleted, "Stage 3 did not complete");
            Assert.IsTrue(SaveManager.Instance.IsStageCompleted(3), "Stage 3 completion not saved");
            Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(1) && SaveManager.Instance.IsStageUnlocked(2) && SaveManager.Instance.IsStageUnlocked(3),
                "Previously unlocked/completed stages must never re-lock");
        }
    }
}
