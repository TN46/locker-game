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

            // Verify initial lock progression: Stage 1 unlocked, Stages 2-40 locked
            Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(1));
            for (int s = 2; s <= 40; s++)
            {
                Assert.IsFalse(SaveManager.Instance.IsStageUnlocked(s), $"Stage {s} should be locked initially");
            }

            // Verify Main Menu buttons exist and Play opens Stage Select with Stages 1-40 paginated
            var playBtnGo = GameObject.Find("PlayButton");
            Assert.IsNotNull(playBtnGo, "PlayButton missing");
            Assert.IsNotNull(GameObject.Find("SettingsButton"), "SettingsButton missing");
            Assert.IsNotNull(GameObject.Find("ProfileButton"), "ProfileButton missing");
            Assert.IsNotNull(GameObject.Find("ExitButton"), "ExitButton missing");

            playBtnGo.GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            yield return null;
            Assert.IsTrue(GameObject.Find("Stage1Button").GetComponent<UnityEngine.UI.Button>().interactable, "Stage 1 should be interactable");
            for (int s = 2; s <= 10; s++)
            {
                Assert.IsFalse(GameObject.Find($"Stage{s}Button").GetComponent<UnityEngine.UI.Button>().interactable, $"Stage {s} should be locked");
            }
            var pageNextBtn = GameObject.Find("Page2Btn")?.GetComponent<UnityEngine.UI.Button>();
            Assert.IsNotNull(pageNextBtn, "Next 10 button (Page2Btn) missing on paginated Stage Select");

            // Page 2 (Stages 11-20)
            pageNextBtn.onClick.Invoke();
            yield return null;
            Assert.IsNull(GameObject.Find("Stage1Button"), "Page 1 cards should be hidden on Page 2");
            for (int s = 11; s <= 20; s++)
            {
                Assert.IsFalse(GameObject.Find($"Stage{s}Button").GetComponent<UnityEngine.UI.Button>().interactable, $"Stage {s} should be locked");
            }

            // Page 3 (Stages 21-30) & Page 4 (Stages 31-40)
            pageNextBtn.onClick.Invoke();
            yield return null;
            for (int s = 21; s <= 30; s++)
            {
                Assert.IsFalse(GameObject.Find($"Stage{s}Button").GetComponent<UnityEngine.UI.Button>().interactable, $"Stage {s} should be locked");
            }
            pageNextBtn.onClick.Invoke();
            yield return null;
            for (int s = 31; s <= 40; s++)
            {
                Assert.IsFalse(GameObject.Find($"Stage{s}Button").GetComponent<UnityEngine.UI.Button>().interactable, $"Stage {s} should be locked");
            }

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
