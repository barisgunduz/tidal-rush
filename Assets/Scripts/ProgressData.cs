using UnityEngine;
#if UNITY_EDITOR
using PlayerPrefs = VoyageTestPrefs;
#endif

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

    private const string LegacyWins = "TidalRush.LegacyWins";
    private const string ChartKey = "TidalRush.Chart.v1.Stars";
    private const string Notice = "TidalRush.ReturnPassage";
    private const string GuidanceKey = "TidalRush.Guidance.v1";
    private const string TipsKey = "TidalRush.Tips";
    public const int Intro = 1, FirstMiss = 2, FirstRush = 4;

    // A returning player can opt in to tips without replaying the introduction.
    public static bool Tips
    {
        get => PlayerPrefs.GetInt(TipsKey, GetUnlockedLevel() == 1 ? 1 : 0) != 0;
        set
        {
            PlayerPrefs.SetInt(TipsKey, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    public static bool NeedsIntro => GetUnlockedLevel() == 1 && Tips &&
        (PlayerPrefs.GetInt(GuidanceKey) & Intro) == 0;

    public static bool TakeTip(int flag)
    {
        int seen = PlayerPrefs.GetInt(GuidanceKey);
        if ((seen & flag) != 0 || !Tips) return false;
        PlayerPrefs.SetInt(GuidanceKey, seen | flag);
        PlayerPrefs.SetInt(TipsKey, 1);
        PlayerPrefs.Save();
        return true;
    }
    private const string BackKey = "TidalRush.EquippedBack";
    private const string EarnedKey = "TidalRush.EarnedBacks";

    // Reconcile old saves and interrupted grants. A replay can only add bits.
    private static void GrantBacks(int total)
    {
        int previous = PlayerPrefs.GetInt(EarnedKey, 1);
        int earned = previous | 1;
        for (int id = 1; id < CardBacks.Designs.Length; id++)
            if (total >= CardBacks.Designs[id].Stars) earned |= 1 << id;
        if (earned == previous) return;
        PlayerPrefs.SetInt(EarnedKey, earned);
        PlayerPrefs.Save();
    }

    public static bool OwnsBack(int id) => id >= 0 && id < CardBacks.Designs.Length &&
        (id == 0 || (PlayerPrefs.GetInt(EarnedKey, 1) & (1 << id)) != 0);

    public static int EquippedBack
    {
        get
        {
            int id = PlayerPrefs.GetInt(BackKey);
            return OwnsBack(id) ? id : 0;
        }
    }

    public static bool EquipBack(int id)
    {
        if (!OwnsBack(id)) return false;
        PlayerPrefs.SetInt(BackKey, id);
        PlayerPrefs.Save();
        return true;
    }

    // Each seal is the permanent clear record itself, including pre-star wins.
    public static bool HasSeal(int port) => port > 0 && port <= LevelCatalog.Instance.Count &&
        port % 5 == 0 && Cleared(port);
    public static int ChartStars => PlayerPrefs.GetInt(ChartKey);
    public static bool Stories
    {
        get => PlayerPrefs.GetInt("TidalRush.Stories", 1) != 0;
        set
        {
            PlayerPrefs.SetInt("TidalRush.Stories", value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    // Freeze legacy inference before either route can open a new stop.
    public static void Migrate()
    {
        if (!PlayerPrefs.HasKey(LegacyWins))
            PlayerPrefs.SetInt(LegacyWins, Mathf.Min(14, GetUnlockedLevel() - 1));
        if (LevelCatalog.Instance.Count > 15 && GetMatchingStars(15) > 0 && GetUnlockedLevel() == 15)
        {
            PlayerPrefs.SetInt(Notice, 1);
            PlayerPrefs.SetInt(UnlockedLevelKey, 16);
        }
        PlayerPrefs.Save();
    }

    public static bool NewWaters => PlayerPrefs.GetInt(Notice) == 1;

    public static void DismissNotice()
    {
        PlayerPrefs.DeleteKey(Notice);
        PlayerPrefs.Save();
    }

    public static bool Cleared(int stop) => GetBestStars(stop) > 0 ||
        stop <= PlayerPrefs.GetInt(LegacyWins, Mathf.Min(14, GetUnlockedLevel() - 1));

    public static void RecordChart(int previews, int mistakes)
    {
        if (GetUnlockedLevel() < 8 || previews < 0 || mistakes < 0) return;
        Migrate();
        int stars = previews > 1 ? 1 : previews == 0 && mistakes == 0 ? 3 : 2;
        PlayerPrefs.SetInt(ChartKey, Mathf.Max(ChartStars, stars));
        if (GetUnlockedLevel() == 8)
        {
            PlayerPrefs.SetInt(UnlockedLevelKey, 9);
            LevelSelection.ReturnAfterUnlock(9);
        }
        PlayerPrefs.Save();
        GetSummary();
    }

    public static int GetMatchingStars(int level) => PlayerPrefs.GetInt(BestStarsKeyPrefix + level);
    private static string Flags(int level) => "TidalRush.Stop." + VoyageRoute.At(level).Id;
    public const int Read = 1, Played = 2, Distinction = 4, Seen = 8;
    public static bool Has(int level, int flag) => (PlayerPrefs.GetInt(Flags(level)) & flag) != 0;

    public static void Mark(int level, int flag)
    {
        string key = Flags(level);
        PlayerPrefs.SetInt(key, PlayerPrefs.GetInt(key) | flag);
        PlayerPrefs.Save();
    }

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
        Migrate();
        var summary = new ProgressSummary(LevelCatalog.Instance.Count, GetUnlockedLevel(), GetBestStars);
        GrantBacks(summary.TotalStars);
        return summary;
    }

    public static int GetUnlockedLevel()
    {
        return Mathf.Clamp(PlayerPrefs.GetInt(UnlockedLevelKey, 1), 1, LevelCatalog.Instance.Count);
    }

    public static void SetUnlockedLevelIfHigher(int newlyUnlockedLevel)
    {
        Migrate();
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
        return level == 8 ? Mathf.Max(ChartStars, GetMatchingStars(level)) : GetMatchingStars(level);
    }

    public static void SetBestStarsIfHigher(int level, int stars)
    {
        if (stars <= GetMatchingStars(level))
        {
            return;
        }

        PlayerPrefs.SetInt(BestStarsKeyPrefix + level, stars);
        PlayerPrefs.Save();
        GetSummary();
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
        if (level <= PlayerPrefs.GetInt(LegacyWins, Mathf.Min(14, GetUnlockedLevel() - 1)) ||
            GetMatchingStars(level) > 0) return pairs;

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
        PlayerPrefs.DeleteKey(BackKey);
        PlayerPrefs.DeleteKey(EarnedKey);
        PlayerPrefs.DeleteKey(ChartKey);
        PlayerPrefs.DeleteKey(Notice);
        PlayerPrefs.SetInt(LegacyWins, 0);

        for (int level = 1; level <= levelCount; level++)
        {
            PlayerPrefs.DeleteKey(Flags(level));
            PlayerPrefs.DeleteKey(BestStarsKeyPrefix + level);
            PlayerPrefs.DeleteKey(BestTimeSecondsKeyPrefix + level);
            PlayerPrefs.DeleteKey(LegacyTimeKeyPrefix + level);
            PlayerPrefs.DeleteKey(BestMovesKeyPrefix + level);
            PlayerPrefs.DeleteKey(BestMatchesKeyPrefix + level);
        }

        PlayerPrefs.Save();
    }
}
