using UnityEngine;

public static class RoundRules
{
    public static int GetHintAllowanceForLevel(int level)
    {
        return VoyageRoute.At(level).Hints;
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
