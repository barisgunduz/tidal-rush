using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum Cue
{
    Tap, Flip, Hint, Match, Miss, Rush, Tick, Win, Loss, Unlock, Stamp, Lantern1, Lantern2, Lantern3
}

// One persistent mix. Each family has a bounded voice so a burst of taps
// cannot accumulate copies of the same sound or drown out a signal.
public sealed class VoyageAudio : MonoBehaviour
{
    private static VoyageAudio instance;
    private readonly AudioSource[] music = new AudioSource[2];
    private readonly AudioSource[] voices = new AudioSource[4];
    private readonly float[] lastStart = new float[4];
    private AudioClip[] clips;
    private int current;
    private bool paused, suspended, echo;
    private float duckUntil, nextImpact;
    private bool musicOn, effectsOn, hapticsOn;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
        if (!instance) new GameObject("VoyageAudio").AddComponent<VoyageAudio>();
    }

    private void Awake()
    {
        instance = this;
        DontDestroyOnLoad(gameObject);
        for (int i = 0; i < music.Length; i++) music[i] = Source(true);
        for (int i = 0; i < voices.Length; i++) voices[i] = Source(false);
        clips = new AudioClip[System.Enum.GetValues(typeof(Cue)).Length];
        foreach (Cue cue in System.Enum.GetValues(typeof(Cue)))
        {
            var clip = Resources.Load<AudioClip>("Audio/" + cue);
            clips[(int)cue] = clip;
            if (clip) clip.LoadAudioData();
            else Debug.LogError("Missing sound " + cue);
        }
        Refresh();
        SceneManager.sceneLoaded += OnScene;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnScene;
        if (instance == this) instance = null;
    }

    private AudioSource Source(bool loop)
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = loop;
        source.volume = loop ? 0 : 0.75f;
        source.spatialBlend = 0;
        return source;
    }

    private void OnScene(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Additive) return;
        paused = echo = false;
        StopEffects();
        string theme = scene.name switch
        {
            "MainGame" => "Current",
            "LevelMap" => "Chart",
            "Settings" when LevelSelection.MapScrollPosition.HasValue => "Chart",
            _ => "Harbor"
        };
        if (!music[current].clip || music[current].clip.name != theme)
        {
            current = 1 - current;
            var source = music[current];
            source.Stop();
            source.volume = 0;
            source.clip = Resources.Load<AudioClip>("Audio/" + theme);
        }
        SyncMusic();
        StartCoroutine(WireControls(scene));
    }

    private IEnumerator WireControls(Scene scene)
    {
        // Map nodes, journal and preference controls are created in Start.
        yield return null;
        if (!scene.isLoaded) yield break;
        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var button in root.GetComponentsInChildren<Button>(true))
            {
                if (!button.TryGetComponent<LanternGraphic>(out _))
                    button.onClick.AddListener(Tap);
            }
            foreach (var toggle in root.GetComponentsInChildren<Toggle>(true))
                toggle.onValueChanged.AddListener(_ => Tap());
        }
    }

    private static void Tap() => Play(Cue.Tap);

    public static void Refresh()
    {
        if (!instance) return;
        instance.effectsOn = SoundSettings.IsSfxEnabled();
        instance.musicOn = SoundSettings.IsMusicEnabled();
        instance.hapticsOn = SoundSettings.HapticsEnabled;
        if (!instance.effectsOn) instance.StopEffects();
        instance.SyncMusic();
    }

    private void StopEffects()
    {
        foreach (var source in voices) source.Stop();
        duckUntil = 0;
    }

    private void SyncMusic()
    {
        foreach (var source in music)
        {
            if (!source.clip) continue;
            if (!musicOn || paused || suspended)
            {
                source.Pause();
                continue;
            }
            source.UnPause();
            if (source == music[current] && !source.isPlaying) source.Play();
        }
    }

    private void Update()
    {
        if (paused || suspended || !musicOn) return;
        bool duck = Time.unscaledTime < duckUntil;
        float target = echo ? 0.08f : duck ? 0.14f : 0.36f;
        for (int i = 0; i < music.Length; i++)
        {
            var source = music[i];
            if (!source.isPlaying) continue;
            float speed = duck && i == current && source.volume > target ? 5f : 0.8f;
            source.volume = Mathf.MoveTowards(source.volume, i == current ? target : 0, speed * Time.unscaledDeltaTime);
            if (i != current && source.volume == 0) source.Stop();
        }
    }

    public static void SetPaused(bool value)
    {
        if (!instance) return;
        instance.paused = value;
        if (value) instance.StopEffects();
        instance.SyncMusic();
    }

    public static void SetEcho(bool value)
    {
        if (!instance) return;
        instance.echo = value;
        instance.StopEffects();
        SetPaused(false);
    }

    private void OnApplicationPause(bool value)
    {
        suspended = value;
        if (value) StopEffects();
        SyncMusic();
    }

    public static void Play(Cue cue)
    {
        if (!instance || instance.suspended || instance.paused && cue != Cue.Tap) return;
        instance.Trigger(cue);
    }

    private void Trigger(Cue cue)
    {
        float now = Time.unscaledTime;
        if (hapticsOn && now >= nextImpact &&
            (cue == Cue.Match || cue == Cue.Rush || cue == Cue.Win || cue == Cue.Stamp))
        {
            nextImpact = now + 0.12f;
            Impact(cue != Cue.Match);
        }
        if (!effectsOn) return;
        int lane = cue switch
        {
            Cue.Tap or Cue.Flip => 0,
            Cue.Tick or Cue.Hint => 1,
            Cue.Lantern1 or Cue.Lantern2 or Cue.Lantern3 => 2,
            _ => 3
        };
        var voice = voices[lane];
        if (lane == 0 && voice.isPlaying && now - lastStart[lane] < 0.055f) return;
        if (cue == Cue.Win || cue == Cue.Loss) StopEffects();
        lastStart[lane] = now;
        voice.clip = clips[(int)cue];
        if (!voice.clip) return;
        voice.Play();
        if (lane >= 2 || cue == Cue.Hint)
            duckUntil = Mathf.Max(duckUntil, now + voice.clip.length);
    }

#if UNITY_IOS && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")]
    private static extern void TidalRushImpact(int strong);
#endif

    private static void Impact(bool strong)
    {
#if UNITY_IOS && !UNITY_EDITOR
        TidalRushImpact(strong ? 1 : 0);
#elif UNITY_ANDROID && !UNITY_EDITOR
        Handheld.Vibrate();
#endif
    }
}
