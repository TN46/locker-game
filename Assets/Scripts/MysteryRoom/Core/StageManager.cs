using System;
using System.Collections;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Coordinates a single mystery room stage: tracks elapsed time, hints, and completion flow.
    /// </summary>
    public class StageManager : MonoBehaviour
    {
        public static StageManager Instance { get; private set; }

        [SerializeField] private StageConfig stageConfig;
        [SerializeField] private LockerController stageLocker;

        private float elapsedSeconds;
        private int hintsUsed;
        private bool stageCompleted;

        public StageConfig Config => stageConfig;
        public float ElapsedSeconds => elapsedSeconds;
        public int HintsUsed => hintsUsed;
        public bool IsStageCompleted => stageCompleted;

        public event Action<StageConfig, float, int> OnStageCompleted;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            if (stageLocker != null)
            {
                stageLocker.OnLockerOpened += HandleLockerOpened;
            }
            if (UIManager.Instance != null && stageConfig != null)
            {
                UIManager.Instance.BindStage(this);
            }
        }

        private void OnDestroy()
        {
            if (stageLocker != null)
            {
                stageLocker.OnLockerOpened -= HandleLockerOpened;
            }
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            if (stageCompleted) return;
            if (GameManager.Instance == null || GameManager.Instance.CurrentState == GameState.Playing)
            {
                elapsedSeconds += Time.deltaTime;
            }
        }

        public void Configure(StageConfig config, LockerController locker)
        {
            stageConfig = config;
            if (stageLocker != null) stageLocker.OnLockerOpened -= HandleLockerOpened;
            stageLocker = locker;
            if (stageLocker != null) stageLocker.OnLockerOpened += HandleLockerOpened;
        }

        public string RequestHint()
        {
            hintsUsed++;
            return stageConfig != null ? stageConfig.hintText : "Explore the room carefully.";
        }

        private void HandleLockerOpened()
        {
            if (stageCompleted) return;
            stageCompleted = true;
            int stageNum = stageConfig != null ? stageConfig.stageNumber : 1;
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.MarkStageCompleted(stageNum, elapsedSeconds);
            }
            StartCoroutine(CompletionSequenceRoutine());
        }

        private IEnumerator CompletionSequenceRoutine()
        {
            yield return new WaitForSeconds(0.85f);

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySfx(SfxType.StageComplete);
            }
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetState(GameState.StageCompleted);
            }

            OnStageCompleted?.Invoke(stageConfig, elapsedSeconds, hintsUsed);
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowStageCompleted(stageConfig, elapsedSeconds, hintsUsed);
            }
        }
    }
}
