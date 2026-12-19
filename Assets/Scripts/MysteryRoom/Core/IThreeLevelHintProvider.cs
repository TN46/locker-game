namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Implemented by Stage 41-70 puzzle controllers to provide 3 graduated hint levels
    /// (Level 1 = subtle clue, Level 2 = target object/mechanism, Level 3 = exact next step).
    /// </summary>
    public interface IThreeLevelHintProvider
    {
        string GetGraduatedHint(int level);
    }
}
