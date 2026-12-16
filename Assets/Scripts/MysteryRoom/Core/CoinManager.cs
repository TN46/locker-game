using System;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Global reusable coin economy manager for all stages (1-20).
    /// Handles first-time locker coin rewards (50 coins/stage), permanent duplicate protection,
    /// and clue purchase deductions (100 coins/clue).
    /// </summary>
    public class CoinManager : MonoBehaviour
    {
        public const int LockerRewardCoins = 50;
        public const int ClueCostCoins = 100;

        public static CoinManager Instance { get; private set; }

        public int Balance => SaveManager.Instance != null ? SaveManager.Instance.GetCoinBalance() : 0;

        public event Action<int, int> OnCoinBalanceChanged; // (previousBalance, newBalance)
        public event Action<int, int> OnStageRewardClaimed; // (stageId, awardedCoins)

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public bool IsRewardClaimed(int stageId)
        {
            return SaveManager.Instance != null && SaveManager.Instance.IsStageRewardClaimed(stageId);
        }

        public bool CanAffordClue()
        {
            return Balance >= ClueCostCoins;
        }

        /// <summary>
        /// Grants the permanent first-time 50-coin locker reward for stageId.
        /// Guarantees coins are rewarded at most once per stage across replays and app restarts.
        /// </summary>
        public bool OnLockerOpened(int stageId, out int awardedAmount)
        {
            awardedAmount = 0;
            if (SaveManager.Instance == null || stageId < 1 || stageId > SaveManager.MaxRewardStages)
            {
                return false;
            }

            if (SaveManager.Instance.IsStageRewardClaimed(stageId))
            {
                return false;
            }

            int before = SaveManager.Instance.GetCoinBalance();
            if (!SaveManager.Instance.TryClaimStageReward(stageId, LockerRewardCoins))
            {
                return false;
            }

            int after = SaveManager.Instance.GetCoinBalance();
            awardedAmount = LockerRewardCoins;
            AudioManager.Instance?.PlaySfx(SfxType.CoinReward);
            OnCoinBalanceChanged?.Invoke(before, after);
            OnStageRewardClaimed?.Invoke(stageId, awardedAmount);
            return true;
        }

        /// <summary>
        /// Deducts 100 coins for a clue purchase if the player has sufficient balance.
        /// Never deducts below zero and immediately persists the updated balance.
        /// </summary>
        public bool TrySpendForClue(int stageId, string clueText)
        {
            if (SaveManager.Instance == null) return false;

            int before = SaveManager.Instance.GetCoinBalance();
            if (before < ClueCostCoins)
            {
                return false;
            }

            if (!SaveManager.Instance.TrySpendCoins(ClueCostCoins, stageId, clueText))
            {
                return false;
            }

            int after = SaveManager.Instance.GetCoinBalance();
            AudioManager.Instance?.PlaySfx(SfxType.CluePurchase);
            OnCoinBalanceChanged?.Invoke(before, after);
            return true;
        }
    }
}
