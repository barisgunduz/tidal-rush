using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class ChartChannel : JournalView
{
    private enum Phase { Closed, Example, Watch, Trace, Result }
    private static readonly int[][] Paths =
    {
        new[] { 12, 8, 9, 5, 6, 2, 3 },
        new[] { 12, 13, 9, 10, 6, 7, 3 },
        new[] { 12, 8, 4, 5, 9, 10, 6, 2, 3 },
        new[] { 12, 13, 14, 10, 9, 5, 1, 2, 3 }
    };
    private readonly LanternGraphic[] buoys = new LanternGraphic[16];
    private readonly TextMeshProUGUI[] labels = new TextMeshProUGUI[16];
    private Phase phase;
    private int[] path;
    private int cursor, previews, mistakes;
    private bool paused;
    private float remaining;
    private TextMeshProUGUI instruction, detail;
    private Button preview, pause, exit;
    private System.Action close, switchRoute;

    public void Bind(RectTransform root, Button primary, Button secondary, System.Action leave, System.Action match)
    {
        close = leave;
        switchRoute = match;
        headingFont = primary.GetComponent<ButtonContent>().Label.font;
        panel = Rect(root, "ChartChannel", 900, 1260, 0, 0);
        Label(panel, "CHART THE CHANNEL", 578, 56);
        instruction = Label(panel, "", 478, 36);
        detail = Label(panel, "", -216, 32);
        detail.color = Teal;
        for (int i = 0; i < buoys.Length; i++)
        {
            int index = i;
            buoys[i] = Lamp(panel, 0, (i % 4 - 1.5f) * 164, 351 - i / 4 * 156, 146);
            buoys[i].name = "Buoy" + i;
            labels[i] = buoys[i].GetComponentInChildren<TextMeshProUGUI>();
            labels[i].fontSize = 36;
            Tap(buoys[i].rectTransform, () => Step(index));
        }
        preview = Control(primary, "Preview", -320, Preview);
        pause = Control(secondary, "Pause", -455, TogglePause);
        exit = Control(secondary, "Exit", -590, Leave);
        panel.gameObject.SetActive(false);
    }

    public void Begin()
    {
        ProgressData.Mark(8, ProgressData.Played);
        panel.gameObject.SetActive(true);
        VoyageAudio.SetEcho(true);
        phase = Phase.Example;
        path = Paths[Random.Range(0, Paths.Length)];
        cursor = previews = mistakes = 0;
        paused = false;
        Draw();
    }

    private void Leave()
    {
        phase = Phase.Closed;
        panel.gameObject.SetActive(false);
        VoyageAudio.SetEcho(false);
        close();
    }

    private void TogglePause()
    {
        if (phase == Phase.Result)
        {
            VoyageAudio.SetEcho(false);
            switchRoute();
            return;
        }
        paused = !paused;
        VoyageAudio.SetPaused(paused);
        Draw();
    }

    private void OnApplicationPause(bool suspended)
    {
        if (suspended && !paused && phase is Phase.Trace or Phase.Watch or Phase.Example)
            TogglePause();
    }

    private void Preview()
    {
        if (paused) return;
        if (phase == Phase.Result) { Begin(); return; }
        if (phase == Phase.Trace) previews++;
        phase = Phase.Watch;
        remaining = path.Length * 0.62f;
        Draw();
    }

    private void Update()
    {
        if (phase != Phase.Watch || paused) return;
        remaining -= Time.unscaledDeltaTime;
        if (remaining > 0) return;
        phase = Phase.Trace;
        Draw();
    }

    private void Step(int index)
    {
        if (paused) return;
        if (phase == Phase.Example)
        {
            if (index == 8) Preview();
            return;
        }
        if (phase != Phase.Trace || index == path[cursor]) return;
        if (cursor > 0 && index == path[cursor - 1])
            cursor--;
        else if (index != path[cursor + 1])
        {
            mistakes++;
            VoyageAudio.Play(Cue.Miss);
            instruction.text = "Off course. Try a nearby buoy.";
            return;
        }
        else if (++cursor == path.Length - 1)
        {
            ProgressData.RecordChart(previews, mistakes);
            phase = Phase.Result;
            VoyageAudio.Play(Cue.Stamp);
        }
        else VoyageAudio.Play(Cue.Flip);
        Draw();
    }

    private void Draw()
    {
        bool result = phase == Phase.Result;
        instruction.text = paused ? "Paused" : phase switch
        {
            Phase.Example => "Practice. Tap 1 above the ship.",
            Phase.Watch => "Remember the numbers in order",
            Phase.Trace => "Tap the next buoy. Tap back to undo.",
            _ => "Safe in port"
        };
        int stars = previews > 1 ? 1 : previews == 0 && mistakes == 0 ? 3 : 2;
        detail.text = paused ? "" : result ? $"{stars} stars    /    Best {ProgressData.ChartStars}    /    Chart stamp" :
            phase == Phase.Example ? "Follow the lights from ship to port" :
            $"Previews   {previews}     /     Wrong turns   {mistakes}";
        preview.gameObject.SetActive(!paused && (result || phase == Phase.Trace));
        preview.GetComponent<ButtonContent>().Label.text = result ? "PLAY AGAIN" : "SHOW PATH";
        pause.GetComponent<ButtonContent>().Label.text = result ? "MATCH CARDS" : paused ? "RESUME" : "PAUSE";
        exit.GetComponent<ButtonContent>().Label.text = "LEVEL MAP";
        for (int i = 0; i < buoys.Length; i++)
        {
            var buoy = buoys[i];
            buoy.gameObject.SetActive(!paused);
            int order = phase == Phase.Example ? (i == 8 ? 1 : -1) : System.Array.IndexOf(path, i);
            bool lit = i == 12 || (order > 0 && (phase != Phase.Trace || order <= cursor));
            buoy.Lit = lit;
            buoy.Shape = i == 3 ? 2 : 0;
            buoy.SetVerticesDirty();
            labels[i].text = i == 12 ? "SHIP" : i == 3 ? "PORT" : lit ? order.ToString() : "";
            labels[i].fontSize = i == 3 || i == 12 ? 26 : 39;
            labels[i].color = lit ? Navy : White;
        }
    }
}
