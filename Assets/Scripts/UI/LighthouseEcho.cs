using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public sealed class LighthouseEcho : MonoBehaviour
{
    private enum Phase { Closed, Story, Example, Watch, Repeat, Miss, Complete }

    private static readonly Color32 Teal = new(79, 209, 197, 255);
    private static readonly Color32 White = new(232, 236, 244, 255);
    private static readonly Color32 Navy = new(15, 20, 32, 255);
    private readonly int[] pattern = new int[6];
    private readonly LanternGraphic[] lights = new LanternGraphic[3];
    private readonly AudioClip[] notes = new AudioClip[3];
    private TMP_FontAsset headingFont, bodyFont;
    private TextMeshProUGUI heading, message, status, marker;
    private RawImage portrait;
    private TextMeshProUGUI chapter;
    private Button action, pause, exit;
    private RectTransform page, panel, map;
    private ScrollRect scroll;
    private CanvasGroup mapGroup;
    private AudioSource speaker;
    private Phase phase;
    private bool paused, slow;
    private float delay;
    private int length, cursor, replays;

    public void Bind(RectTransform safeArea, RectTransform third, Button primary, Button secondary,
        TMP_FontAsset font, ScrollRect mapScroll, Texture2D miraPortrait)
    {
        map = safeArea;
        scroll = mapScroll;
        headingFont = primary.GetComponent<ButtonContent>().Label.font;
        bodyFont = font;
        var entry = Rect(third.parent, "FirstBuoy", 210, 168, 0, 0);
        entry.anchorMin = entry.anchorMax = new Vector2(0.19f, third.anchorMin.y);
        entry.anchoredPosition = Vector2.up * (third.anchoredPosition.y - 16);
        var buoy = Lamp(entry, 1, 0, 22, 104);
        buoy.Lit = true;
        marker = Label(entry, "", -58, 27, 210);
        RefreshMarker();
        Tap(entry, Open);

        var log = Rect(map, "Logbook", 184, 88, 365, -188);
        log.anchorMin = log.anchorMax = new Vector2(0.5f, 1);
        Label(log, "LOGBOOK", 0, 28, 184).color = Teal;
        Tap(log, Open);

        // A sibling shields the entire canvas. Keep the original scroll position.
        if (!map.TryGetComponent(out mapGroup))
            mapGroup = map.gameObject.AddComponent<CanvasGroup>();
        page = Rect(map.parent, "LighthouseEcho", 0, 0, 0, 0);
        page.anchorMin = Vector2.zero;
        page.anchorMax = Vector2.one;
        page.gameObject.AddComponent<Image>().color = Navy;
        panel = Rect(page, "Journal", 900, 1200, 0, 0);
        portrait = Rect(panel, "Mira", 296, 296, -276, 300).gameObject.AddComponent<RawImage>();
        portrait.texture = miraPortrait;
        portrait.raycastTarget = false;
        chapter = Label(panel, "TALE    /    MIRA", 400, 30, 504);
        chapter.rectTransform.anchoredPosition = new Vector2(156, 400);
        chapter.alignment = TextAlignmentOptions.Left;
        chapter.color = Teal;
        heading = Label(panel, "LIGHTHOUSE ECHO", 489, 62);
        message = Label(panel, "", 320, 40, 820, true);
        status = Label(panel, "", -138, 33);
        status.color = Teal;
        for (int i = 0; i < lights.Length; i++)
        {
            int index = i;
            lights[i] = Lamp(panel, i, (i - 1) * 260, 79, 226);
            Tap(lights[i].rectTransform, () => Signal(index));
        }
        action = Control(primary, "Action", -264, Act);
        pause = Control(secondary, "Pause", -407, TogglePause);
        exit = Control(secondary, "Exit", -550, Close);
        exit.GetComponent<ButtonContent>().Label.text = "SAIL ON";
        page.gameObject.SetActive(false);
    }

    private static RectTransform Rect(Transform parent, string id, float w, float h, float x, float y)
    {
        var rect = new GameObject(id, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.gameObject.layer = parent.gameObject.layer;
        rect.SetParent(parent, false);
        rect.sizeDelta = new Vector2(w, h);
        rect.anchoredPosition = new Vector2(x, y);
        return rect;
    }

    private TextMeshProUGUI Label(Transform parent, string text, float y, float size,
        float width = 880, bool body = false)
    {
        var label = Rect(parent, "Caption", width, body ? 220 : size * 1.6f, 0, y)
            .gameObject.AddComponent<TextMeshProUGUI>();
        label.font = body ? bodyFont : headingFont;
        label.alignment = TextAlignmentOptions.Center;
        label.color = White;
        label.text = text;
        label.fontSize = size;
        label.raycastTarget = false;
        return label;
    }

    private LanternGraphic Lamp(Transform parent, int index, float x, float y, float size)
    {
        var lamp = Rect(parent, "Lantern" + (index + 1), size, size, x, y)
            .gameObject.AddComponent<LanternGraphic>();
        lamp.Shape = index;
        lamp.raycastTarget = false;
        if (parent == panel)
            Label(lamp.transform, (index + 1).ToString(), 0, 58, 100);
        return lamp;
    }

    private static void Tap(RectTransform rect, UnityAction callback)
    {
        Graphic target = rect.GetComponent<LanternGraphic>();
        if (!target)
        {
            target = rect.gameObject.AddComponent<Image>();
            target.color = Color.clear;
        }
        target.raycastTarget = true;
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = target;
        button.onClick.AddListener(callback);
    }

    private Button Control(Button source, string id, float y, UnityAction callback)
    {
        var button = Instantiate(source, panel);
        button.name = id;
        button.onClick = new Button.ButtonClickedEvent();
        button.onClick.AddListener(callback);
        var rect = (RectTransform)button.transform;
        rect.anchorMin = rect.anchorMax = Vector2.one * 0.5f;
        rect.anchoredPosition = Vector2.up * y;
        var content = button.GetComponent<ButtonContent>();
        content.SetWidth(630);
        content.Icon.gameObject.SetActive(false);
        content.Label.rectTransform.anchoredPosition = Vector2.zero;
        content.Label.rectTransform.sizeDelta = new Vector2(600, 72);
        content.Label.fontSize = 38;
        return button;
    }

    private void RefreshMarker()
    {
        marker.text = ProgressData.EchoBest < 0 ? "MIRA" : "STAMPED";
        marker.color = Teal;
    }

    private void Open()
    {
        scroll.StopMovement();
        mapGroup.interactable = false;
        page.gameObject.SetActive(true);
        VoyageMotion.Enter(this, page.gameObject);
        phase = Phase.Story;
        replays = 0;
        paused = false;
        Draw();
    }

    private void Close()
    {
        phase = Phase.Closed;
        if (speaker) speaker.Stop();
        page.gameObject.SetActive(false);
        mapGroup.interactable = true;
        RefreshMarker();
    }

    private void TogglePause()
    {
        paused = !paused;
        if (paused && speaker) speaker.Stop();
        Draw();
    }

    private void OnApplicationPause(bool suspended)
    {
        if (suspended && !paused && pause && pause.isActiveAndEnabled) TogglePause();
    }

    private void Act()
    {
        if (paused) return;
        switch (phase)
        {
            case Phase.Story:
            case Phase.Complete:
                replays = 0;
                phase = Phase.Example;
                Draw();
                break;
            case Phase.Miss:
            case Phase.Repeat:
                replays++;
                Watch(true);
                break;
        }
    }

    private void Watch(bool replay)
    {
        slow = replay;
        phase = Phase.Watch;
        cursor = -1;
        delay = 0.55f;
        Draw();
    }

    private void Update()
    {
        if (phase == Phase.Closed) return;
        panel.position = map.TransformPoint(map.rect.center);
        panel.localScale = Vector3.one * Mathf.Min(1f, map.rect.height / 1260, map.rect.width / 920);
        if (paused || phase != Phase.Watch) return;
        delay -= Time.unscaledDeltaTime;
        if (delay > 0) return;
        cursor++;
        if (cursor == length)
        {
            cursor = 0;
            phase = Phase.Repeat;
        }
        else
        {
            delay = slow ? 1.25f : 0.82f;
            Tone(pattern[cursor]);
        }
        Draw();
    }

    private void Signal(int index)
    {
        if (paused) return;
        if (phase == Phase.Example)
        {
            if (index != 0) return;
            length = 3;
            pattern[0] = Random.Range(0, 3);
            for (int i = 1; i < pattern.Length; i++)
                pattern[i] = (pattern[i - 1] + Random.Range(1, 3)) % 3;
            Tone(index);
            Watch(false);
            return;
        }
        if (phase != Phase.Repeat) return;
        Tone(index);
        if (pattern[cursor] != index)
            phase = Phase.Miss;
        else if (++cursor == length)
        {
            if (length < pattern.Length)
            {
                length++;
                Watch(false);
                return;
            }
            ProgressData.RecordEcho(replays);
            phase = Phase.Complete;
            StartCoroutine(VoyageMotion.Accent(lights[1].transform, 0));
        }
        Draw();
    }

    private void Draw()
    {
        bool story = phase == Phase.Story || phase == Phase.Complete;
        bool stamped = ProgressData.EchoBest >= 0;
        portrait.gameObject.SetActive(story);
        chapter.gameObject.SetActive(story);
        message.rectTransform.anchoredPosition = story ? new Vector2(156, 282) : new Vector2(0, 320);
        message.rectTransform.sizeDelta = new Vector2(story ? 504 : 820, 220);
        message.fontSize = story ? 34 : 40;
        message.alignment = story ? TextAlignmentOptions.Left : TextAlignmentOptions.Center;
        pause.gameObject.SetActive(!story);
        ((RectTransform)exit.transform).anchoredPosition = Vector2.down * (story ? 407 : 550);
        pause.GetComponent<ButtonContent>().Label.text = paused ? "RESUME" : "PAUSE";
        action.gameObject.SetActive(!paused && (story || phase == Phase.Miss || phase == Phase.Repeat));
        action.GetComponent<ButtonContent>().Label.text = story ?
            (stamped ? "PLAY AGAIN" : "TRY SIGNAL") : "REPLAY SLOWLY";
        heading.text = paused ? "PAUSED" : "LIGHTHOUSE ECHO";
        int active = -1;
        message.text = status.text = "";
        if (!paused)
        {
            switch (phase)
            {
                case Phase.Story:
                case Phase.Complete:
                    message.text = stamped
                        ? "A boat caught our signal. That last bit of wick was just enough."
                        : "I fixed my lamp at the first buoy. Can you send the harbor its signal?";
                    status.text = stamped ? $"Harbor stamp   /   Fewest replays   {ProgressData.EchoBest}"
                        : "Complete the signal for this stamp";
                    if (stamped) active = 1;
                    break;
                case Phase.Example:
                    message.text = "Tap the lit lantern to practice.\nThen watch for three lights.";
                    status.text = "Tap 1";
                    active = 0;
                    break;
                case Phase.Watch:
                    message.text = $"Watch the signal\n{cursor + 1} / {length}";
                    active = cursor < 0 ? -1 : pattern[cursor];
                    status.text = active < 0 ? "Get ready" : $"Lantern {active + 1}";
                    break;
                case Phase.Repeat:
                    message.text = $"Your turn\n{cursor} / {length}";
                    status.text = "Tap the lanterns in order";
                    break;
                case Phase.Miss:
                    message.text = "The signal faded.\nWatch it again at a slower pace.";
                    status.text = $"Signal length   {length}";
                    break;
            }
        }
        for (int i = 0; i < lights.Length; i++)
        {
            var lamp = lights[i];
            lamp.rectTransform.anchoredPosition = new Vector2((i - 1) * 260, story ? 28 : 79);
            lamp.Lit = active == i;
            lamp.Stamped = story && i == 1;
            lamp.SetVerticesDirty();
            var number = lamp.GetComponentInChildren<TextMeshProUGUI>(true);
            number.gameObject.SetActive(!story);
            number.color = lamp.Lit ? Navy : White;
        }
    }

    private void Tone(int index)
    {
        if (!SoundSettings.IsSfxEnabled()) return;
        if (!speaker)
        {
            speaker = gameObject.AddComponent<AudioSource>();
            speaker.playOnAwake = false;
        }
        if (!notes[index])
        {
            const int rate = 24000;
            float frequency = index == 0 ? 392 : index == 1 ? 494 : 587;
            var samples = new float[rate / 4];
            for (int i = 0; i < samples.Length; i++)
            {
                float t = (float)i / rate;
                samples[i] = Mathf.Sin(2 * Mathf.PI * frequency * t) * Mathf.Min(1, t * 120)
                    * Mathf.Exp(-20 * t) * 0.2f;
            }
            notes[index] = AudioClip.Create("Lantern", samples.Length, 1, rate, false);
            notes[index].SetData(samples, 0);
        }
        speaker.PlayOneShot(notes[index]);
    }

    private void OnDestroy()
    {
        foreach (var note in notes)
            if (note) Destroy(note);
    }
}
