using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MysteryRoomPuzzle.Tests
{
    public class Stage1PlayModeTests
    {
        [UnityTest]
        public IEnumerator Stage1_FullGameplayAndUnlockFlow_Passes()
        {
            if (SaveManager.Instance != null) SaveManager.Instance.ResetAllProgress();

            AsyncOperation load = SceneManager.LoadSceneAsync("Stage1_Room", LoadSceneMode.Single);
            while (!load.isDone) yield return null;
            yield return null;
            yield return null;

            SaveManager.Instance?.ResetAllProgress();

            // Verify EventSystem + InputSystemUIInputModule + Canvas layout
            EventSystem es = Object.FindFirstObjectByType<EventSystem>();
            Assert.IsNotNull(es, "EventSystem missing in Stage1_Room");
            Assert.IsNotNull(es.GetComponent<InputSystemUIInputModule>(), "InputSystemUIInputModule missing");
            Canvas.ForceUpdateCanvases();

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
            KeyholeController keyhole = Object.FindFirstObjectByType<KeyholeController>();
            KeyItem hiddenKey = Object.FindFirstObjectByType<KeyItem>();
            InteractionManager interaction = InteractionManager.Instance;
            InventoryManager inventory = InventoryManager.Instance;
            StageManager stage = StageManager.Instance;

            Assert.IsNotNull(locker, "LockerController missing");
            Assert.IsNotNull(keyhole, "KeyholeController missing");
            Assert.IsNotNull(hiddenKey, "Hidden KeyItem missing");
            Assert.IsNotNull(interaction, "InteractionManager missing");
            Assert.IsNotNull(inventory, "InventoryManager missing");
            Assert.IsNotNull(stage, "StageManager missing");

            Assert.IsFalse(locker.IsOpen, "Locker must start closed");
            Assert.AreEqual(0, inventory.CollectedKeys.Count, "Inventory must start empty (no auto-pickup)");

            // 1. Try keyhole without key -> must stay locked
            keyhole.Interact(interaction);
            Assert.IsFalse(keyhole.IsUnlocked, "Keyhole unlocked without key");
            Assert.IsFalse(locker.IsOpen, "Locker opened without key");

            // 2. Try locker directly without key -> must stay locked
            locker.Interact(interaction);
            Assert.IsFalse(locker.IsOpen, "Locker opened on direct interact without key");

            // 3. Inspect Flower Vase
            GameObject vaseGo = GameObject.Find("FlowerVase");
            Assert.IsNotNull(vaseGo, "FlowerVase missing");
            InteractiveObject vase = vaseGo.GetComponent<InteractiveObject>();
            Assert.IsNotNull(vase, "FlowerVase InteractiveObject missing");
            vase.Interact(interaction);
            Assert.AreEqual(GameState.Inspecting, GameManager.Instance.CurrentState);
            interaction.EndInspect();
            Assert.AreEqual(GameState.Playing, GameManager.Instance.CurrentState);

            // 3.5 Verify real Physics.Raycast hits hidden key and top keyhole cleanly
            Vector3 keyCenter = hiddenKey.GetComponentInChildren<Collider>().bounds.center;
            Vector3 keyRayOrigin = keyCenter + new Vector3(0f, 0.35f, 0.55f);
            Assert.IsTrue(Physics.Raycast(keyRayOrigin, (keyCenter - keyRayOrigin).normalized, out RaycastHit keyHit, 2.0f), "Raycast to Stage 1 hidden key missed");
            Assert.IsNotNull(keyHit.collider.GetComponentInParent<KeyItem>(), "Raycast near vase did not hit KeyItem");

            Vector3 khCenter = keyhole.GetComponentInChildren<Collider>().bounds.center;
            Vector3 khRayOrigin = khCenter + keyhole.transform.forward * 1.2f;
            Assert.IsTrue(Physics.Raycast(khRayOrigin, (khCenter - khRayOrigin).normalized, out RaycastHit khHit, 2.5f), "Raycast to Stage 1 TopKeyhole missed");
            Assert.IsNotNull(khHit.collider.GetComponentInParent<KeyholeController>(), "Raycast to locker front was blocked before hitting TopKeyhole");

            // 4. Discover and collect hidden key behind vase
            hiddenKey.Interact(interaction);
            Assert.IsTrue(inventory.HasKey("key_stage1_vase"), "Key not added to inventory");
            Assert.AreEqual("key_stage1_vase", inventory.SelectedKeyId, "Collected key should be selectable/selected");

            // 5. Insert key into Top Keyhole
            keyhole.Interact(interaction);

            float timeout = 4.0f;
            while (!stage.IsStageCompleted && timeout > 0f)
            {
                timeout -= Time.unscaledDeltaTime;
                yield return null;
            }

            Assert.IsTrue(keyhole.IsUnlocked, "Top keyhole failed to unlock");
            Assert.IsFalse(inventory.IsKeyAvailable("key_stage1_vase"), "Used key should be marked used");
            Assert.IsTrue(locker.IsOpen, "Locker door failed to open");
            Assert.IsTrue(stage.IsStageCompleted, "Stage 1 did not complete");
            Assert.IsTrue(SaveManager.Instance.IsStageCompleted(1), "Stage 1 completion not saved");
            Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(2), "Stage 2 was not unlocked");
            Assert.IsFalse(SaveManager.Instance.IsStageUnlocked(3), "Stage 3 should still be locked after Stage 1");
        }
    }
}
