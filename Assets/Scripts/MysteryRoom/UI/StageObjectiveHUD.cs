using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Keeps the clean Stage-number/title-only HUD parity across Stages 21-40 (no instruction/checklist clutter).
    /// </summary>
    public class StageObjectiveHUD : MonoBehaviour
    {
        public static StageObjectiveHUD Instance { get; private set; }

        [SerializeField] private int stageNumber = 21;
        [SerializeField] private string stageTitle = "";
        [SerializeField] private string mysteryIntroDescription = "";
        [SerializeField] private string[] objectiveSteps;
        [SerializeField] private int currentStepIndex = 0;

        public bool IsIntroOpen => false;

        public void ConfigureObjectiveHud(int stageNum, string title, string introDesc, string[] steps)
        {
            stageNumber = stageNum;
            stageTitle = title;
            mysteryIntroDescription = introDesc;
            objectiveSteps = steps;
            currentStepIndex = 0;
        }

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void SetStepCompleted(int completedStepIdx)
        {
            if (completedStepIdx + 1 > currentStepIndex)
                currentStepIndex = completedStepIdx + 1;
        }

        public void DismissIntro()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.PuzzleModal)
                GameManager.Instance.SetState(GameState.Playing);
        }
    }
}
