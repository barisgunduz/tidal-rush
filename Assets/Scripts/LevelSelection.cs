using UnityEngine;

// A one-time request for the next MainGame load. Retry uses the active board.
public static class LevelSelection
{
    private static int? pendingLevel;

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
    }
}
