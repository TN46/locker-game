using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MysteryRoomPuzzle.Tests
{
    public class MainMenuPlayModeTests
    {
        [UnityTest]
        public IEnumerator MainMenu_UI_StageLockProgression_And_SceneLoad_Passes()
        {
            AsyncOperation load = SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Single);
            while (!load.isDone) yield return null;
            yield return null;
            yield return null;

            SaveManager.Instance.ResetAllProgress();

            EventSystem es = Object.FindFirstObjectByType<EventSystem>();
            Assert.IsNotNull(es, "EventSystem missing in MainMenu");
            Assert.IsNotNull(es.GetComponent<InputSystemUIInputModule>(), "InputSystemUIInputModule missing in MainMenu");

            Canvas.ForceUpdateCanvases();
            Assert.IsNotNull(UIManager.Instance, "UIManager missing in MainMenu");
            Assert.AreEqual(GameState.MainMenu, GameManager.Instance.CurrentState);

            // Verify initial lock progression: Stage 1 unlocked, Stage 2 & 3 locked
            Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(1));
            Assert.IsFalse(SaveManager.Instance.IsStageUnlocked(2));
            Assert.IsFalse(SaveManager.Instance.IsStageUnlocked(3));

            // Verify Main Menu buttons exist
            Assert.IsNotNull(GameObject.Find("PlayButton"), "PlayButton missing");
            Assert.IsNotNull(GameObject.Find("SettingsButton"), "SettingsButton missing");
            Assert.IsNotNull(GameObject.Find("ProfileButton"), "ProfileButton missing");
            Assert.IsNotNull(GameObject.Find("ExitButton"), "ExitButton missing");

            // Load Stage 1 via GameManager
            GameManager.Instance.LoadStage(1);
            yield return null;
            yield return null;
            float wait = 3f;
            while (SceneManager.GetActiveScene().name != "Stage1_Room" && wait > 0f)
            {
                wait -= Time.unscaledDeltaTime;
                yield return null;
            }
            Assert.AreEqual("Stage1_Room", SceneManager.GetActiveScene().name);
            Assert.IsNotNull(InventoryManager.Instance, "InventoryManager must exist in Stage1_Room");
            Assert.AreEqual(GameState.Playing, GameManager.Instance.CurrentState);
        }
    }
}
