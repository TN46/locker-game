using System;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum PuzzleType
    {
        SingleKey,
        Password,
        TwoKeys,
        ThreeKeys,
        FourKeys
    }

    [Serializable]
    public struct KeyholeRequirement
    {
        public string keyholeId;
        public string slotLabel;
        public string requiredKeyId;
    }

    /// <summary>
    /// Per-stage configuration ScriptableObject defining puzzle rules, clues, and completion text.
    /// </summary>
    [CreateAssetMenu(fileName = "StageConfig", menuName = "MysteryRoom/Stage Config")]
    public class StageConfig : ScriptableObject
    {
        [Header("Stage Identity")]
        public int stageNumber = 1;
        public string stageTitle = "Stage 1 - The Parlor Locker";
        public string sceneName = "Stage1_Room";
        public PuzzleType puzzleType = PuzzleType.SingleKey;

        [Header("Puzzle Requirements")]
        public string[] requiredKeyIds;
        public KeyholeRequirement[] keyholeMappings;
        public string targetPassword = "";

        [Header("Player Guidance")]
        [TextArea(2, 4)]
        public string objectiveText = "Search the room for the hidden key and unlock the locker.";
        [TextArea(2, 4)]
        public string hintText = "Look closely near the flower vase on the wooden table.";
        [TextArea(2, 4)]
        public string completionMessage = "Locker unlocked! Stage 2 is now available.";
    }
}
