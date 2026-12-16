using UnityEngine;

public static class RoundRules
{
    public static int GetHintAllowanceForLevel(int level)
    {
        if (level <= 3) return 3;
        // Give an extra demonstration when a new rotation first appears.
        if (level <= 6 || level == 11 || level == 13) return 2;
        return 1;
    }

    // A fresh deal requires exploration even with perfect recall.
    public static int MoveTarget(int pairs) => Mathf.CeilToInt(1.9f * pairs);

    public static int TimeTarget(float seconds) => Mathf.FloorToInt(seconds * 0.7f);

    public static int CalculateStarRating(int moves, float elapsed, int moveTarget, int timeTarget)
    {
        if (moves > moveTarget) return 1;
        return elapsed <= timeTarget ? ProgressSummary.StarsPerLevel : 2;
    }
}
