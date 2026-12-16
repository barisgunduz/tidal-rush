public static class RoundRules
{
    // Fresh allowance per level attempt, not a persistent pool: 1-3 get 3,
    // 4-6 get 2, 7-9 get 1, 10+ get 0 (hint button stays visible but
    // disabled/dimmed there, matching the difficulty curve past the time
    // floor - see PRD.md's level progression table).
    public static int GetHintAllowanceForLevel(int level)
    {
        if (level <= 3)
        {
            return 3;
        }
        if (level <= 6)
        {
            return 2;
        }
        if (level <= 9)
        {
            return 1;
        }
        return 0;
    }

    // Weighted 0.6 toward moveRatio rather than timeRatio: past the 15s
    // time floor (PRD.md level 10+) timeRatio increasingly reflects
    // reaction speed rather than skill, while moveRatio (memory accuracy)
    // stays a meaningful signal at any grid size. Both ratios are already
    // normalized to the level's own par (LevelData's time limit and
    // pairCount), so the same thresholds apply uniformly across levels
    // without needing to scale per difficulty. Thresholds are tuned so
    // perfect moves alone always clears 2 stars, and 3 stars needs both
    // accuracy and time to spare.
    public static int CalculateStarRating(float timeRatio, float moveRatio)
    {
        float combinedScore = 0.4f * timeRatio + 0.6f * moveRatio;

        if (combinedScore >= 0.75f)
        {
            return ProgressSummary.StarsPerLevel;
        }

        if (combinedScore >= 0.45f)
        {
            return 2;
        }

        return 1;
    }
}
