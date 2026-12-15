using UnityEngine;

// One-time requests between the map and gameplay. Neither changes saved progress.
public static class LevelSelection
{
    private static int? pendingLevel;
    private static int? pendingRetry;

    public static void ReturnAfterLoss(int level)
    {
        Clear();
        pendingRetry = level;
    }

    public static int? ConsumeRetry()
    {
        int? retry = pendingRetry;
        pendingRetry = null;
        return retry >= 1 && retry <= ProgressData.GetUnlockedLevel() ? retry : null;
    }

    public static bool TrySelect(int level)
    {
        if (level < 1 || level > ProgressData.GetUnlockedLevel())
        {
            Clear();
            return false;
        }

        pendingLevel = level;
        return true;
    }

    public static int ConsumeOrContinue()
    {
        int unlocked = ProgressData.GetUnlockedLevel();
        int selected = pendingLevel ?? unlocked;
        Clear();
        return selected <= unlocked ? selected : unlocked;
    }

    // Also reset when entering Play Mode with domain reload disabled.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Clear()
    {
        pendingLevel = null;
        pendingRetry = null;
    }
}
