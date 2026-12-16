using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MysteryRoomPuzzle
{
    public enum GameState
    {
        MainMenu,
        StageSelect,
        Playing,
        Paused,
        Inspecting,
        Keypad,
        WirePuzzle,
        ClueModal,
        PuzzleModal,
        StageCompleted
    }

    /// <summary>
    /// Top-level coordinator for game state, scene loading, and stage unlock boundaries.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameState CurrentState { get; private set; } = GameState.MainMenu;
        public int CurrentStageNumber { get; private set; } = 1;

        public bool CanPlayerMove => CurrentState == GameState.Playing;
        public bool CanCameraLook => CurrentState == GameState.Playing;

        public event Action<GameState> OnStateChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Application.targetFrameRate = 60;
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                SceneManager.sceneLoaded -= HandleSceneLoaded;
            }
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            SyncStateFromSceneName(scene.name);
        }

        private void Start()
        {
            SyncStateFromSceneName(SceneManager.GetActiveScene().name);
        }

        private void SyncStateFromSceneName(string active)
        {
            if (active.StartsWith("Stage") && active.EndsWith("_Room"))
            {
                string numPart = active.Substring(5, active.Length - 10);
                if (int.TryParse(numPart, out int parsed))
                {
                    CurrentStageNumber = Mathf.Clamp(parsed, 1, SaveManager.MaxSupportedStages);
                    SetState(GameState.Playing);
                }
            }
            else if (active == "MainMenu")
            {
                SetState(GameState.MainMenu);
            }
        }

        public void SetState(GameState newState)
        {
            CurrentState = newState;
            Time.timeScale = (newState == GameState.Paused) ? 0f : 1f;
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetPausedDuck(newState == GameState.Paused);
            }
            OnStateChanged?.Invoke(newState);
        }

        public void LoadMainMenu()
        {
            Time.timeScale = 1f;
            SetState(GameState.MainMenu);
            SceneManager.LoadScene("MainMenu");
        }

        public void LoadStage(int stageNumber)
        {
            if (stageNumber < 1 || stageNumber > SaveManager.MaxSupportedStages)
            {
                Debug.LogWarning($"Stage {stageNumber} scene is not yet available (playable stages: 1-{SaveManager.MaxSupportedStages}).");
                UIManager.Instance?.ShowToast($"Stage {stageNumber} is unlocked! Coming in the next update.", false);
                return;
            }
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageUnlocked(stageNumber))
            {
                Debug.LogWarning($"Stage {stageNumber} is locked.");
                return;
            }

            Time.timeScale = 1f;
            CurrentStageNumber = stageNumber;
            SetState(GameState.Playing);
            SceneManager.LoadScene($"Stage{stageNumber}_Room");
        }

        public void RestartCurrentStage()
        {
            LoadStage(CurrentStageNumber);
        }

        public void LoadNextStage()
        {
            int next = CurrentStageNumber + 1;
            if (next <= SaveManager.MaxSupportedStages)
            {
                LoadStage(next);
            }
            else
            {
                LoadMainMenu();
            }
        }

        public void ReplayGameFromStageOne()
        {
            LoadStage(1);
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
