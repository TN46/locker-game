using System;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Persistent per-stage coin reward & clue purchase tracking record (sized for stages 1-20).
    /// </summary>
    [Serializable]
    public struct StageRewardData
    {
        public int stageId;
        public bool rewardClaimed;
        public int cluePurchasesCount;
        public string lastPurchasedClue;
    }
}
