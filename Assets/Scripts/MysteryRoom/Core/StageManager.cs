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
        [SerializeField] private CoinRewardController coinReward;

        private float elapsedSeconds;
        private int hintsUsed;
        private bool stageCompleted;
        private bool rewardClaimedThisRun;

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
                if (coinReward == null) coinReward = stageLocker.GetComponent<CoinRewardController>();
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
            coinReward = stageLocker != null ? stageLocker.GetComponent<CoinRewardController>() : null;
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
            int awarded = 0;
            if (coinReward == null && stageLocker != null)
            {
                coinReward = stageLocker.GetComponent<CoinRewardController>();
            }
            if (coinReward != null)
            {
                awarded = coinReward.ProcessLockerOpenedReward();
            }
            else if (CoinManager.Instance != null)
            {
                CoinManager.Instance.OnLockerOpened(stageNum, out awarded);
            }
            rewardClaimedThisRun = awarded > 0;
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.MarkStageCompleted(stageNum, elapsedSeconds);
            }
            StartCoroutine(CompletionSequenceRoutine());
        }

        private IEnumerator CompletionSequenceRoutine()
        {
            yield return new WaitForSeconds(0.85f);

            int stageNum = stageConfig != null ? stageConfig.stageNumber : 1;
            bool isFinalStage = stageNum >= SaveManager.MaxSupportedStages;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySfx(isFinalStage ? SfxType.VictoryFanfare : SfxType.StageComplete);
                if (isFinalStage) AudioManager.Instance.PlayVictoryMusic();
            }
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetState(GameState.StageCompleted);
            }

            OnStageCompleted?.Invoke(stageConfig, elapsedSeconds, hintsUsed);
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowStageCompleted(stageConfig, elapsedSeconds, hintsUsed, rewardClaimedThisRun ? CoinManager.LockerRewardCoins : 0);
            }
        }
    }
}
