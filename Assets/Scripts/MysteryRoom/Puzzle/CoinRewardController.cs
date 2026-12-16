using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Reusable component attached to every stage locker that displays 50 gold coins inside
    /// when unclaimed, hides them (empty locker) when already claimed, and grants +50 coins once upon opening.
    /// </summary>
    public class CoinRewardController : MonoBehaviour
    {
        [Header("Reward Configuration")]
        [SerializeField] private int stageId = 1;
        [SerializeField] private LockerController targetLocker;
        [SerializeField] private GameObject coinPileVisual;
        [SerializeField] private Transform coinSpawnOrigin;

        private bool handledThisSession;

        public int StageId => stageId;
        public bool IsCoinPileVisible => coinPileVisual != null && coinPileVisual.activeSelf;
        public bool RewardClaimedThisRun { get; private set; }
        public int AwardedCoinsThisRun { get; private set; }

        public void ConfigureReward(int id, LockerController locker, GameObject coinVisual, Transform spawnOrigin = null)
        {
            stageId = id;
            targetLocker = locker;
            coinPileVisual = coinVisual;
            coinSpawnOrigin = spawnOrigin != null ? spawnOrigin : (coinVisual != null ? coinVisual.transform : transform);
        }

        private void Start()
        {
            if (targetLocker == null) targetLocker = GetComponent<LockerController>();
            if (targetLocker != null)
            {
                targetLocker.OnLockerOpened += HandleLockerOpened;
            }
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.OnProgressChanged += RefreshPileVisibility;
            }

            RefreshPileVisibility();
        }

        private void OnDestroy()
        {
            if (targetLocker != null)
            {
                targetLocker.OnLockerOpened -= HandleLockerOpened;
            }
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.OnProgressChanged -= RefreshPileVisibility;
            }
        }

        public void RefreshPileVisibility()
        {
            bool alreadyClaimed = CoinManager.Instance != null
                ? CoinManager.Instance.IsRewardClaimed(stageId)
                : (SaveManager.Instance != null && SaveManager.Instance.IsStageRewardClaimed(stageId));

            if (coinPileVisual != null)
            {
                // Empty locker if reward already claimed!
                coinPileVisual.SetActive(!alreadyClaimed);
            }
        }

        private void HandleLockerOpened()
        {
            ProcessLockerOpenedReward();
        }

        /// <summary>
        /// Idempotent handler invoked when the stage locker finishes opening.
        /// Safe regardless of subscriber invocation order.
        /// </summary>
        public int ProcessLockerOpenedReward()
        {
            if (handledThisSession) return AwardedCoinsThisRun;
            handledThisSession = true;

            int awarded = 0;
            bool claimedNow = CoinManager.Instance != null && CoinManager.Instance.OnLockerOpened(stageId, out awarded);
            RewardClaimedThisRun = claimedNow && awarded > 0;
            AwardedCoinsThisRun = RewardClaimedThisRun ? awarded : 0;

            if (RewardClaimedThisRun)
            {
                if (coinPileVisual != null) coinPileVisual.SetActive(false);

                Vector3 worldOrigin = coinSpawnOrigin != null
                    ? coinSpawnOrigin.position
                    : transform.position + Vector3.up * 0.96f;

                UIManager.Instance?.PlayCoinRewardFlight(worldOrigin, awarded);
                UIManager.Instance?.ShowToast($"Locker Unlocked! +{awarded} Gold Coins!", false, 2.8f);
            }
            else
            {
                if (coinPileVisual != null) coinPileVisual.SetActive(false);
            }

            return AwardedCoinsThisRun;
        }
    }
}
