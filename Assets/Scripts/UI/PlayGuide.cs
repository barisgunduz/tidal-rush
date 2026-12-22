using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The guide has no live board or clock. Each exercise is local to this page.
public sealed class PlayGuide : JournalView
{
    private enum Topic { Match, Hint, Rush, Preview, Marked, Turns, Echo, Chart, Stars }
    private static readonly string[] Titles =
    {
        "Match pairs", "Use a hint", "Tidal Rush", "Preview", "Lit pair",
        "Match direction", "Lighthouse Echo", "Chart the Channel", "Earn stars"
    };

    private RectTransform safe, overlay;
    private CanvasGroup group;
    private Button source;
    private Action begin;
    private Topic topic;
    private TextMeshProUGUI message;
    private int first, matches, step;
    private bool showing, done;
    private readonly bool[] found = new bool[6];
    private readonly Image[] faces = new Image[6];
    private readonly Image[] symbols = new Image[6];
    private static readonly int[] Deal = { 4, 1, 3, 1, 4, 3 };
    private static readonly int[] Echo = { 1, 0, 2 };
    private static readonly int[] Course = { 3, 4, 1, 2 };

    public void BindSettings(RectTransform area, Button button)
    {
        headingFont = button.GetComponent<ButtonContent>().Label.font;
        var help = Rect(area,"HowToPlay",254,110,302,742);
        Label(help,"HOW TO PLAY",0,31,254).color = Teal;
        Tap(help,() => Show(area,button,null));
    }

    public void Show(RectTransform area, Button button, Action launch)
    {
        if (overlay) return;
        safe = area;
        source = button;
        begin = launch;
        headingFont = bodyFont = button.GetComponent<ButtonContent>().Label.font;
        if (!area.TryGetComponent(out group)) group = area.gameObject.AddComponent<CanvasGroup>();
        group.interactable = false;
        overlay = Rect(area.parent,"PlayGuide",0,0,0,0);
        overlay.anchorMin = Vector2.zero;
        overlay.anchorMax = Vector2.one;
        overlay.gameObject.AddComponent<Image>().color = Navy;
        if (begin == null) Menu();
        else StartLesson(Topic.Match);
    }

    private void LateUpdate()
    {
        if (!panel) return;
        panel.position = safe.TransformPoint(safe.rect.center);
        // The guide is a sibling of the safe area, so it does not inherit its scale.
        Vector2 available = Vector2.Scale(safe.rect.size, safe.localScale);
        panel.localScale = Vector3.one * Mathf.Min(1f, Mathf.Min(available.x / 940f, available.y / 1360f));
    }

    private void Close()
    {
        if (!overlay) return;
        group.interactable = true;
        overlay.gameObject.SetActive(false);
        Destroy(overlay.gameObject);
        overlay = null;
        if (begin == null) return;
        ProgressData.TakeTip(ProgressData.Intro);
        if (!done) ProgressData.Tips = false;
        begin();
    }

    private void Page(string title, string caption)
    {
        if (panel)
        {
            panel.gameObject.SetActive(false);
            Destroy(panel.gameObject);
        }
        panel = Rect(overlay,"Lesson",900,1300,0,0);
        Label(panel,caption,588,30).color = Teal;
        Label(panel,title,500,56);
        LateUpdate();
    }

    private void ButtonAt(string title, int y, UnityEngine.Events.UnityAction action)
    {
        var button = Control(source,title,y,action);
        button.GetComponent<ButtonContent>().Label.text = title;
    }

    private void Link(string title, int x, int y, UnityEngine.Events.UnityAction action)
    {
        var link = Rect(panel,title,420,114,x,y);
        Label(link,title,0,35,420).color = Teal;
        Tap(link,action);
    }

    private void Menu()
    {
        Page("HOW TO PLAY","PRACTICE    /    NO TIMER OR RECORDS");
        for (int i=0; i<Titles.Length; i++)
        {
            var lesson = (Topic)i;
            Link(Titles[i],i==8 ? 0 : i%2==0 ? -220 : 220,360-i/2*123,() => StartLesson(lesson));
        }
        Link(ProgressData.Tips ? "Tips   ON" : "Tips   OFF",-220,-282,() =>
        {
            ProgressData.Tips = !ProgressData.Tips;
            Menu();
        });
        Link(ProgressData.Stories ? "Encounters   ON" : "Encounters   OFF",220,-282,() =>
        {
            ProgressData.Stories = !ProgressData.Stories;
            Menu();
        });
        Label(panel,"Map invites can be hidden. Games stay in Logbook.",-390,30);
        ButtonAt("SETTINGS",-540,Close);
    }

    private void StartLesson(Topic lesson)
    {
        topic = lesson;
        first = -1;
        matches = step = 0;
        done = false;
        showing = topic is Topic.Preview or Topic.Marked or Topic.Echo or Topic.Chart;
        Array.Clear(found,0,found.Length);
        Page(Titles[(int)topic],begin == null ? "PRACTICE    /    NO TIMER" : "FIRST PAIR    /    NO TIMER");
        message = Label(panel,"",330,37,834,true);
        if (topic == Topic.Stars) Stars();
        else if (topic is Topic.Echo or Topic.Chart) Signals();
        else Cards();
        Footer();
    }

    private void Footer()
    {
        if (begin != null)
        {
            ButtonAt(done ? "PLAY LEVEL 1" : "SKIP TIPS",-480,Close);
            return;
        }
        Link("Try again",-220,-494,() => StartLesson(topic));
        Link("All lessons",220,-494,Menu);
        ButtonAt("SETTINGS",-605,Close);
    }

    private void Finish(string text)
    {
        done = true;
        message.text = text;
        message.color = Teal;
        if (begin == null) return;
        var button = panel.Find("SKIP TIPS");
        button.name = "PLAY LEVEL 1";
        button.GetComponent<ButtonContent>().Label.text = button.name;
    }

    private Image Art(Transform parent, Sprite sprite, float size)
    {
        var image = Rect(parent,"Art",size,size,0,0).gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.raycastTarget = false;
        return image;
    }

    private void Cards()
    {
        message.text = topic switch
        {
            Topic.Hint => "Tap HINT to see a pair. In a round the clock keeps running.",
            Topic.Rush => "Match three pairs in a row. A miss or hint breaks the streak.",
            Topic.Preview => "Remember the waves. Hide the cards, then find both waves.",
            Topic.Marked => "Remember the lit pair. Match it first for an optional goal.",
            Topic.Turns => "Pick two anchors pointing the same way. Direction counts.",
            _ => "Tap either framed card. Then find its twin."
        };
        for (int i=0; i<6; i++)
        {
            int id = i;
            var tile = Rect(panel,"Card"+i,213,213,(i%3-1)*240,102-i/3*233);
            if (topic == Topic.Match && Deal[i] == 4)
                Art(tile,CardBacks.Instance.Card,223).color = Teal;
            faces[i] = Art(tile,CardBacks.Instance.Card,203);
            symbols[i] = Art(tile,null,131);
            Tap(tile,() => Pick(id));
        }
        Paint();
        if (topic == Topic.Hint)
            ButtonAt("HINT",-345,() =>
            {
                showing = true;
                Paint();
                panel.Find("HINT").gameObject.SetActive(false);
                message.text = "Remember these anchors. Tap one to start.";
            });
        else if (showing)
            ButtonAt("HIDE CARDS",-345,() =>
            {
                showing = false;
                Paint();
                panel.Find("HIDE CARDS").gameObject.SetActive(false);
            });
        else if (topic == Topic.Rush)
            Label(panel,"In play, a final pair ends the round immediately.",-345,30);
        else if (begin != null)
            Label(panel,"You can practice again in Settings.",-324,32);
    }

    private int Identity(int i) => topic == Topic.Turns ? i%3 : Deal[i];

    private void Paint(int second = -1)
    {
        for (int i=0; i<6; i++)
        {
            bool visible = found[i] || i==first || i==second || topic is Topic.Turns or Topic.Rush ||
                (showing && (topic == Topic.Preview || Deal[i] == 4));
            int design = visible ? (topic == Topic.Turns ? 4 : Deal[i]) : 0;
            faces[i].color = found[i] ? Teal : visible ? White : CardBacks.Designs[0].Paper;
            symbols[i].sprite = CardBacks.Instance.Emblem(design);
            symbols[i].color = visible ? Navy : Teal;
            symbols[i].transform.localRotation = Quaternion.Euler(0,0,topic == Topic.Turns ? i%3*90 : 0);
            faces[i].transform.localScale = i==first && second<0 ? Vector3.one*0.89f : Vector3.one;
        }
    }

    private void Pick(int i)
    {
        if (done || i == first || found[i] || (showing && topic != Topic.Hint)) return;
        if (topic == Topic.Hint && !showing && first < 0 && step == 0) return;
        showing = false;
        step++;
        if (first < 0)
        {
            first = i;
            Paint();
            message.text = topic == Topic.Match && Deal[i] == 4 ?
                "An anchor. Tap the other framed card." : "Find the same symbol and direction.";
            return;
        }
        int a = first;
        Paint(i);
        first = -1;
        if (Identity(a)!=Identity(i))
        {
            message.text = "Different cards. They stay in place. Tap a card to try again.";
            if (topic == Topic.Rush)
            {
                Array.Clear(found,0,found.Length);
                matches = 0;
                Paint();
                message.text = "Streak reset. Try three clean pairs.";
            }
            return;
        }
        if ((topic is Topic.Marked or Topic.Hint && Deal[i]!=4) || (topic==Topic.Preview && Deal[i]!=1))
        {
            message.text = topic == Topic.Preview ? "Try the waves." : "Try the anchors.";
            return;
        }
        found[a] = found[i] = true;
        Paint();
        if (topic == Topic.Rush && ++matches < 3)
        {
            message.text = $"Rush   {matches} / 3. Find the next pair.";
            return;
        }
        Finish(topic switch
        {
            Topic.Rush => "Rush adds 2 seconds, up to twice per round.",
            Topic.Hint => "Pair found. Hinted pairs give no Rush charge.",
            Topic.Marked => "Bonus goal complete. You can still win if you miss it.",
            Topic.Preview => "Pair found. Previews end before the clock starts.",
            Topic.Turns => "Both directions match.",
            _ => "Pair found. The first flip or hint starts the real clock."
        });
    }

    private void Signals()
    {
        bool echo = topic == Topic.Echo;
        message.text = echo ? "Remember the order   2, 1, 3. Hide it, then repeat it." :
            "Remember the path from ship to port. Tap neighboring buoys.";
        int[] order = echo ? Echo : Course;
        for (int i=0; i<(echo ? 3 : 6); i++)
        {
            int id = i;
            var lamp = Lamp(panel,echo ? i : 0,(i%3-1)*245,echo ? 0 : 99-i/3*214,199);
            lamp.name = "Signal"+i;
            var label = lamp.GetComponentInChildren<TextMeshProUGUI>();
            int rank = Array.IndexOf(order,i);
            label.fontSize = echo ? 54 : 33;
            label.text = echo ? (i+1).ToString() : i==3 ? "SHIP" : i==2 ? "PORT" : rank>0 ? rank.ToString() : "";
            lamp.Lit = !echo && rank>=0;
            label.color = lamp.Lit ? Navy : White;
            Tap(lamp.rectTransform,() =>
            {
                if (showing || done) return;
                if (id != order[step])
                {
                    message.text = "Choose another light or use Try again to review.";
                    return;
                }
                step++;
                if (!echo)
                {
                    lamp.Lit = true;
                    lamp.SetVerticesDirty();
                    label.color = Navy;
                    if (id != 2) label.text = rank.ToString();
                }
                if (step == order.Length)
                    Finish(echo ? "Signal complete. Slow replay is available in Echo." :
                        "In port. In play you can undo a step or show the path again.");
                else message.text = $"Correct   {step} / {order.Length}. Tap the next light.";
            });
        }
        ButtonAt("HIDE PATTERN",-330,() =>
        {
            showing = false;
            panel.Find("HIDE PATTERN").gameObject.SetActive(false);
            message.text = echo ? "Repeat the three numbers." : "Tap the first buoy above or beside the ship.";
            if (echo) return;
            step = 1;
            foreach (var lamp in panel.GetComponentsInChildren<LanternGraphic>())
            {
                var label = lamp.GetComponentInChildren<TextMeshProUGUI>();
                if (label.text == "SHIP") continue;
                lamp.Lit = false;
                lamp.SetVerticesDirty();
                label.color = White;
                if (label.text!="PORT") label.text = "";
            }
        });
    }

    private void Stars()
    {
        var data = LevelCatalog.Instance.GetLevel(1);
        int moves = RoundRules.MoveTarget(data.columns*data.rows/2);
        int time = RoundRules.TimeTarget(data.timeLimitSeconds);
        message.text = $"Level 1 gives one star for a win, two in {moves} moves or fewer and three if also within {time}s.";
        Label(panel,"Try a winning result",144,34).color = Teal;
        void Trial(int m, int seconds, int y)
        {
            ButtonAt($"{m} MOVES    /    {seconds}s",y,() =>
            {
                int stars = RoundRules.CalculateStarRating(m,seconds,moves,time);
                message.text = stars == 3 ? "Three stars. Both targets met." :
                    stars == 2 ? $"Two stars. Try {time}s or less." : $"One star. Try {moves} moves or fewer.";
            });
        }
        Trial(moves+1,time,16);
        Trial(moves,time+1,-140);
        Trial(moves,time,-296);
    }
}
