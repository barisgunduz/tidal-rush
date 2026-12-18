#if UNITY_EDITOR
using UnityEngine;

// Play Mode checks never touch the player's save, even if interrupted.
public static class VoyageTestPrefs
{
    public static bool Testing;
    private static string Key(string key) => Testing ? "Stage10.Test." + key : key;
    public static bool HasKey(string key) => PlayerPrefs.HasKey(Key(key));
    public static int GetInt(string key, int fallback = 0) => PlayerPrefs.GetInt(Key(key), fallback);
    public static float GetFloat(string key, float fallback) => PlayerPrefs.GetFloat(Key(key), fallback);
    public static void SetInt(string key, int value) => PlayerPrefs.SetInt(Key(key), value);
    public static void SetFloat(string key, float value) => PlayerPrefs.SetFloat(Key(key), value);
    public static void DeleteKey(string key) => PlayerPrefs.DeleteKey(Key(key));
    public static void Save() => PlayerPrefs.Save();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset() => Testing = false;
}
#endif
