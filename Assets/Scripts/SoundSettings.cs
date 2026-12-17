using UnityEngine;

// Independent of progress resets. Vibration is opt-in.
public static class SoundSettings
{
    private const string SfxEnabledKey = "TidalRush.SfxEnabled";
    private const string MusicEnabledKey = "TidalRush.MusicEnabled";
    private const string HapticsKey = "TidalRush.HapticsEnabled";
    public static bool HapticsEnabled => PlayerPrefs.GetInt(HapticsKey, 0) == 1;

    public static void SetHapticsEnabled(bool enabled) => Save(HapticsKey, enabled);

    private static void Save(string key, bool enabled)
    {
        PlayerPrefs.SetInt(key, enabled ? 1 : 0);
        PlayerPrefs.Save();
        VoyageAudio.Refresh();
    }

    public static bool IsSfxEnabled()
    {
        return PlayerPrefs.GetInt(SfxEnabledKey, 1) == 1;
    }

    public static void SetSfxEnabled(bool enabled)
    {
        Save(SfxEnabledKey, enabled);
    }

    public static bool IsMusicEnabled()
    {
        return PlayerPrefs.GetInt(MusicEnabledKey, 1) == 1;
    }

    public static void SetMusicEnabled(bool enabled)
    {
        Save(MusicEnabledKey, enabled);
    }
}
