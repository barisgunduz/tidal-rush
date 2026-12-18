using UnityEngine;

// One-time requests between the map and gameplay. Neither changes saved progress.
public static class LevelSelection
{
    private static int? pendingLevel;
    public static bool Practice { get; private set; }
    private static int? pendingRetry;
    private static int? pendingUnlock;
    public static float? MapScrollPosition { get; private set; }

    public static void RememberMap(float position, int? retry)
    {
        Clear();
        MapScrollPosition = Mathf.Clamp01(position);
        pendingRetry = retry;
    }

    public static void ReturnAfterUnlock(int level)
    {
        Clear();
        pendingUnlock = level;
    }

    public static bool ConsumeUnlock(int unlockedLevel)
    {
        bool reveal = pendingUnlock == unlockedLevel;
        pendingUnlock = null;
        return reveal;
    }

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

    public static bool TrySelect(int level, bool practice = false)
    {
        if (level < 1 || level > ProgressData.GetUnlockedLevel())
        {
            Clear();
            return false;
        }

        Practice = practice;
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
        Practice = false;
        pendingLevel = null;
        pendingRetry = null;
        pendingUnlock = null;
        MapScrollPosition = null;
    }
}
