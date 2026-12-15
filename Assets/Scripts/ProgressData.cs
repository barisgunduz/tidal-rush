using UnityEngine;

// Shared by gameplay, the main menu and Settings.
public static class ProgressData
{
    private const string UnlockedLevelKey = "TidalRush.UnlockedLevel";
    private const string BestStarsKeyPrefix = "TidalRush.BestStars.";
    private const string BestTimeSecondsKeyPrefix = "TidalRush.BestTimeSeconds.";

    public static int GetUnlockedLevel()
    {
        return Mathf.Clamp(PlayerPrefs.GetInt(UnlockedLevelKey, 1), 1, LevelCatalog.Instance.Count);
    }

    public static void SetUnlockedLevelIfHigher(int newlyUnlockedLevel)
    {
        newlyUnlockedLevel = Mathf.Min(newlyUnlockedLevel, LevelCatalog.Instance.Count);
        if (newlyUnlockedLevel <= GetUnlockedLevel())
        {
            return;
        }

        PlayerPrefs.SetInt(UnlockedLevelKey, newlyUnlockedLevel);
        PlayerPrefs.Save();
    }

    public static int GetBestStars(int level)
    {
        return PlayerPrefs.GetInt(BestStarsKeyPrefix + level, 0);
    }

    public static void SetBestStarsIfHigher(int level, int stars)
    {
        if (stars <= GetBestStars(level))
        {
            return;
        }

        PlayerPrefs.SetInt(BestStarsKeyPrefix + level, stars);
        PlayerPrefs.Save();
    }

    // Zero means no timed win has been recorded, including on older saves.
    public static float GetBestTimeSeconds(int level)
    {
        return PlayerPrefs.GetFloat(BestTimeSecondsKeyPrefix + level, 0f);
    }

    public static void SetBestTimeIfFaster(int level, float elapsedSeconds)
    {
        if (level < 1 || level > LevelCatalog.Instance.Count ||
            !float.IsFinite(elapsedSeconds) || elapsedSeconds <= 0f)
        {
            return;
        }

        float best = GetBestTimeSeconds(level);
        if (best > 0f && elapsedSeconds >= best)
        {
            return;
        }

        PlayerPrefs.SetFloat(BestTimeSecondsKeyPrefix + level, elapsedSeconds);
        PlayerPrefs.Save();
    }

    public static void ResetProgress()
    {
        LevelSelection.Clear();
        int levelCount = LevelCatalog.Instance.Count;
        PlayerPrefs.SetInt(UnlockedLevelKey, 1);

        for (int level = 1; level <= levelCount; level++)
        {
            PlayerPrefs.DeleteKey(BestStarsKeyPrefix + level);
            PlayerPrefs.DeleteKey(BestTimeSecondsKeyPrefix + level);
        }

        PlayerPrefs.Save();
    }
}
