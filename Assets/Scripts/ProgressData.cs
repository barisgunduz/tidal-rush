using UnityEngine;

public readonly struct ProgressSummary
{
    public const int StarsPerLevel = 3;

    public int LevelCount { get; }
    public int CompletedLevels { get; }
    public int TotalStars { get; }
    public int MaxStars => LevelCount * StarsPerLevel;
    public float CompletionPercent => LevelCount == 0 ? 0f : 100f * CompletedLevels / LevelCount;

    public ProgressSummary(int levelCount, int unlockedLevel, System.Func<int, int> getBestStars)
    {
        LevelCount = levelCount;
        int completed = 0;
        int total = 0;
        for (int level = 1; level <= levelCount; level++)
        {
            int stars = Mathf.Clamp(getBestStars(level), 0, StarsPerLevel);
            total += stars;

            // Sequential unlocks prove earlier wins even on saves that predate stars.
            if (level < unlockedLevel || stars > 0)
            {
                completed++;
            }
        }

        CompletedLevels = completed;
        TotalStars = total;
    }
}

// Shared by gameplay, the main menu and Settings.
public static class ProgressData
{
    private const string UnlockedLevelKey = "TidalRush.UnlockedLevel";
    private const string BestStarsKeyPrefix = "TidalRush.BestStars.";
    // Preserve pre-first-tap records separately. The two clocks are not comparable.
    private const string LegacyTimeKeyPrefix = "TidalRush.BestTimeSeconds.";
    private const string BestTimeSecondsKeyPrefix = "TidalRush.BestTimeSeconds.v2.";
    private const string BestMovesKeyPrefix = "TidalRush.BestMoves.";
    private const string BestMatchesKeyPrefix = "TidalRush.BestMatches.";
    private const string EchoBestKey = "TidalRush.LighthouseEcho.BestReplays";

    // A perfect run uses zero replays. Missing records have no stamp yet.
    public static int EchoBest => PlayerPrefs.GetInt(EchoBestKey, -1);

    public static void RecordEcho(int replays)
    {
        if (replays < 0 || (EchoBest >= 0 && EchoBest <= replays)) return;
        PlayerPrefs.SetInt(EchoBestKey, replays);
        PlayerPrefs.Save();
    }

    public static ProgressSummary GetSummary()
    {
        return new ProgressSummary(LevelCatalog.Instance.Count, GetUnlockedLevel(), GetBestStars);
    }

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

    // Older saves have no move record until the next win on this level.
    public static int GetBestMoves(int level)
    {
        return PlayerPrefs.GetInt(BestMovesKeyPrefix + level, 0);
    }

    public static void SetBestMovesIfLower(int level, int moves)
    {
        if (level < 1 || level > LevelCatalog.Instance.Count || moves <= 0)
        {
            return;
        }

        int best = GetBestMoves(level);
        if (best > 0 && moves >= best)
        {
            return;
        }

        PlayerPrefs.SetInt(BestMovesKeyPrefix + level, moves);
        PlayerPrefs.Save();
    }

    public static int RecordMatches(int level, int matches)
    {
        LevelData data = LevelCatalog.Instance.GetLevel(level);
        int pairs = data.columns * data.rows / 2;
        // Older saves already prove a full match count for every completed level.
        if (level < GetUnlockedLevel() || GetBestStars(level) > 0) return pairs;

        string key = BestMatchesKeyPrefix + level;
        int best = Mathf.Clamp(PlayerPrefs.GetInt(key, 0), 0, pairs);
        matches = Mathf.Clamp(matches, 0, pairs);
        if (matches <= best) return best;

        PlayerPrefs.SetInt(key, matches);
        PlayerPrefs.Save();
        return matches;
    }

    public static void ResetProgress()
    {
        LevelSelection.Clear();
        int levelCount = LevelCatalog.Instance.Count;
        PlayerPrefs.SetInt(UnlockedLevelKey, 1);
        PlayerPrefs.DeleteKey(EchoBestKey);

        for (int level = 1; level <= levelCount; level++)
        {
            PlayerPrefs.DeleteKey(BestStarsKeyPrefix + level);
            PlayerPrefs.DeleteKey(BestTimeSecondsKeyPrefix + level);
            PlayerPrefs.DeleteKey(LegacyTimeKeyPrefix + level);
            PlayerPrefs.DeleteKey(BestMovesKeyPrefix + level);
            PlayerPrefs.DeleteKey(BestMatchesKeyPrefix + level);
        }

        PlayerPrefs.Save();
    }
}
