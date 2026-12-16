using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MysteryRoomPuzzle.Tests
{
    public class Stage4PlayModeTests
    {
        [UnityTest]
        public IEnumerator Stage4_MoveVaseRevealGoldenKeyAndUnlock_Passes()
        {
            AsyncOperation load = SceneManager.LoadSceneAsync("Stage4_Room", LoadSceneMode.Single);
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

            MovableVase vase = Object.FindFirstObjectByType<MovableVase>();
            KeyItem goldenKey = Object.FindFirstObjectByType<KeyItem>();
            KeyholeController keyhole = Object.FindFirstObjectByType<KeyholeController>();
            LockerController locker = Object.FindFirstObjectByType<LockerController>();
            InteractionManager interaction = InteractionManager.Instance;
            InventoryManager inventory = InventoryManager.Instance;
            StageManager stage = StageManager.Instance;

            Assert.IsNotNull(vase, "Stage 4 MovableVase missing");
            Assert.IsNotNull(goldenKey, "Stage 4 Golden Key missing");
            Assert.IsNotNull(keyhole, "Stage 4 KeyholeController missing");
            Assert.IsNotNull(locker, "Stage 4 LockerController missing");
            Assert.IsNotNull(GameObject.Find("Armchair"), "Stage 4 Chair missing");
            Assert.IsNotNull(GameObject.Find("FramedPicture"), "Stage 4 Small Wall Painting missing");
            Assert.IsNotNull(stage, "Stage 4 StageManager missing");

            inventory.ClearInventory();

            // 1. Key must NOT be visible or collectible before moving the vase
            Assert.IsFalse(vase.HasMoved, "Vase must not start moved");
            Assert.IsFalse(goldenKey.IsRevealed, "Golden Key must be hidden when entering Stage 4");
            foreach (Renderer r in goldenKey.GetComponentsInChildren<Renderer>(true))
            {
                Assert.IsFalse(r.enabled, "Hidden key renderer must be disabled before moving vase");
            }
            goldenKey.Interact(interaction);
            Assert.AreEqual(0, inventory.CollectedKeys.Count, "Key must NOT be collectible before moving vase");

            // 2. Locker cannot be opened without collecting the key
            keyhole.Interact(interaction);
            locker.Interact(interaction);
            Assert.IsFalse(keyhole.IsUnlocked, "Keyhole unlocked without key");
            Assert.IsFalse(locker.IsOpen, "Locker opened without key");

            // 3. Interact with Flower Vase to move it and reveal the Golden Key
            Vector3 vaseStartPos = vase.transform.position;
            vase.Interact(interaction);
            float moveWait = 1.5f;
            while (!vase.HasMoved && moveWait > 0f)
            {
                moveWait -= Time.unscaledDeltaTime;
                yield return null;
            }
            Assert.IsTrue(vase.HasMoved, "Vase did not complete move animation");
            Assert.Greater(Vector3.Distance(vaseStartPos, vase.transform.position), 0.2f, "Vase position did not move");
            Assert.IsTrue(goldenKey.IsRevealed, "Golden Key was not revealed after moving vase");

            // 4. Raycast hits revealed Golden Key cleanly and player collects it
            Vector3 keyCenter = goldenKey.GetComponentInChildren<Collider>().bounds.center;
            Vector3 rayOrigin = keyCenter + new Vector3(0f, 0.55f, 0.45f);
            Assert.IsTrue(Physics.Raycast(rayOrigin, (keyCenter - rayOrigin).normalized, out RaycastHit keyHit, 2.0f), "Raycast to revealed Golden Key missed");
            Assert.IsNotNull(keyHit.collider.GetComponentInParent<KeyItem>(), "Raycast did not hit revealed Golden Key");

            goldenKey.Interact(interaction);
            Assert.IsTrue(inventory.HasKey("key_stage4_vase"), "Golden Key not added to inventory");
            Assert.AreEqual("key_stage4_vase", inventory.SelectedKeyId, "Golden Key should be selected");

            // 5. Insert Golden Key into locker keyhole and verify unlock + Stage 5 unlocked
            keyhole.Interact(interaction);
            float timeout = 4.0f;
            while (!stage.IsStageCompleted && timeout > 0f)
            {
                timeout -= Time.unscaledDeltaTime;
                yield return null;
            }

            Assert.IsTrue(keyhole.IsUnlocked, "Stage 4 keyhole did not unlock");
            Assert.IsTrue(locker.IsOpen, "Stage 4 locker did not open");
            Assert.IsTrue(stage.IsStageCompleted, "Stage 4 did not complete");
            Assert.IsTrue(SaveManager.Instance.IsStageCompleted(4), "Stage 4 completion not saved");
            Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(5), "Stage 5 was not unlocked after completing Stage 4");
        }
    }
}
