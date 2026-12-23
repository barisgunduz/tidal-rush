using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed partial class VoyageBook : JournalView
{
    private RectTransform map, overlay, root;
    private ScrollRect scroll;
    private CanvasGroup group;
    private Button primary, secondary;
    private ChartChannel channel;
    private LighthouseEcho echo;
    private System.Action<int,bool> launch;
    private int index, filter, initialStars;
    private bool expanded;
    private TextMeshProUGUI logLabel;
    private int invitationIndex = -1;

    private RectTransform MapLink(string id, float x)
    {
        var link = Rect(map, id, 244, 100, x, -178);
        link.anchorMin = link.anchorMax = new Vector2(0.5f, 1);
        Bar(link, 244, 84, 0, CardBacks.Designs[0].Paper);
        Bar(link, 244, 3, -42, Teal);
        return link;
    }

    private bool HasInvitation => invitationIndex >= 0 && ProgressData.Stories &&
        !ProgressData.Has(LogPage.All[invitationIndex].Stop, ProgressData.Seen);

    private void RefreshLogLink()
    {
        logLabel.text = HasInvitation ? "LOGBOOK\n<size=24>NEW PAGE</size>" : "LOGBOOK";
        logLabel.color = HasInvitation ? Teal : White;
    }

    public void Bind(RectTransform safe, Button play, Button back, TMP_FontAsset font,
        ScrollRect list, LighthouseEcho signal, System.Action<int,bool> start)
    {
        map = safe;
        scroll = list;
        primary = play;
        secondary = back;
        echo = signal;
        launch = start;
        headingFont = play.GetComponent<ButtonContent>().Label.font;
        bodyFont = font;
        initialStars = ProgressData.ChartStars;
        if (!map.TryGetComponent(out group)) group = map.gameObject.AddComponent<CanvasGroup>();
        overlay = Rect(map.parent, "Voyage", 0,0,0,0);
        overlay.anchorMin = Vector2.zero;
        overlay.anchorMax = Vector2.one;
        overlay.gameObject.AddComponent<Image>().color = Navy;
        root = Rect(overlay, "Contents", 900,1320,0,0);
        channel = gameObject.AddComponent<ChartChannel>();
        channel.Bind(root, play, back, Close, () => launch(8,false));
        overlay.gameObject.SetActive(false);
        var heading = map.Find("MapHeading");
        heading.Find("LeftRule").gameObject.SetActive(false);
        heading.Find("RightRule").gameObject.SetActive(false);
        ((RectTransform)heading).anchoredPosition = Vector2.down * 178;
        var collection = MapLink("Collection", -324);
        Label(collection, "COLLECTION", 0, 31, 236);
        Tap(collection, OpenCollection);

        var log = MapLink("Logbook", 324);
        logLabel = Label(log, "LOGBOOK", 0, 31, 236);
        logLabel.rectTransform.sizeDelta = new Vector2(236, 84);
        int last = ProgressData.GetUnlockedLevel();
        if (!ProgressData.Cleared(last)) last--;
        if (last >= 5) invitationIndex = System.Array.FindIndex(LogPage.All, p => p.Stop == last);
        RefreshLogLink();
        Tap(log, () =>
        {
            if (HasInvitation) index = invitationIndex;
            filter = 0;
            Browse(0);
        });

        if (ProgressData.NewWaters)
        {
            Page("NEW WATERS", "Return passage", 0);
            Label(panel,"Your records are safe.\n15 more stops are open beyond home.",100,38,800,true);
            Action("SET SAIL", -300, () => { ProgressData.DismissNotice(); Close(); }, true);
        }
    }

    private void Update()
    {
        if (!overlay.gameObject.activeSelf) return;
        root.position = map.TransformPoint(map.rect.center);
        root.localScale = Vector3.one * Mathf.Min(1, map.rect.width / 940, map.rect.height / 1360);
    }

    private void Close()
    {
        group.interactable = true;
        overlay.gameObject.SetActive(false);
        if (ProgressData.ChartStars != initialStars) SceneManager.LoadScene("LevelMap");
    }

    private void Page(string title, string subtitle, int region, bool harbor = true)
    {
        HideSea();
        scroll.StopMovement();
        group.interactable = false;
        overlay.gameObject.SetActive(true);
        if (panel)
        {
            panel.gameObject.SetActive(false);
            Destroy(panel.gameObject);
        }
        panel = Rect(root,"Page",900,1300,0,0);
        Label(panel,subtitle,590,31).color = Teal;
        Label(panel,title,508,52);
        if (!harbor) { Update(); return; }
        var print = Rect(panel,"Harbor",730,190,0,345).gameObject.AddComponent<HarborPrint>();
        print.raycastTarget = false;
        print.Region = region;
        print.Channel = ProgressData.ChartStars > 0;
        print.Echo = ProgressData.EchoBest >= 0;
        Update();
    }

    private void Action(string text, int y, UnityAction callback, bool main = false)
    {
        var button = Control(main ? primary : secondary, text, y, callback);
        button.GetComponent<ButtonContent>().Label.text = text;
    }

    private void Link(string title, float x, int y, UnityAction callback, int width = 270)
    {
        var link = Rect(panel,title,width,90,x,y);
        Label(link,title,0,30,width).color = Teal;
        Tap(link,callback);
    }

    public bool Choose(int level)
    {
        bool fork = level == 8;
        bool rest = level > 1 && level % 5 == 1;
        if (!fork && !rest && level != 9 && level != 13 && level != 15 && level != 30) return false;
        var stop = VoyageRoute.At(level);
        var data = LevelCatalog.Instance.GetLevel(level);
        Page(VoyageRoute.Regions[stop.Region], $"STOP   {level}", stop.Region);
        string info = $"{data.rows * data.columns / 2} pairs    /    {data.timeLimitSeconds}s";
        if (fork)
        {
            info += $"    /    Best {ProgressData.GetMatchingStars(8)} stars\nChart   6 to 8 steps    /    Best {ProgressData.ChartStars} stars\nOnly your higher rating counts.";
            Label(panel,"Three stars for a clean crossing. Two with up to one extra preview.",-54,30,800,true);
        }
        else info += "\n" + stop.Prompt + "\nFree practice earns no stars.";
        Label(panel,info,126,36,820,true);
        Action("MATCH CARDS",-175,() => launch(level,false),true);
        if (fork) Action("CHART THE CHANNEL",-320,Chart);
        else Action(rest ? "PRACTICE   4 PAIRS" : "PRACTICE",-320,() => launch(level,true));
        Action("LEVEL MAP",-465,Close);
        return true;
    }

    private void Chart()
    {
        panel.gameObject.SetActive(false);
        HideSea();
        channel.Begin();
    }

    private bool Includes(LogPage entry)
    {
        if (!ProgressData.Cleared(entry.Stop)) return false;
        return filter switch
        {
            1 or 2 or 3 => entry.Region == filter - 1,
            4 => entry.Type == "FACT",
            5 => entry.Type == "HISTORY",
            6 => entry.Type == "TALE",
            _ => true
        };
    }

    private void Browse(int delta)
    {
        var pages = LogPage.All;
        for (int i = 0; i < pages.Length; i++)
        {
            index = (index + delta + pages.Length) % pages.Length;
            if (Includes(pages[index])) break;
            if (delta == 0) delta = 1;
        }
        expanded = false;
        Draw();
    }

    private void Draw()
    {
        var p = LogPage.All[index];
        bool found = Includes(p);
        int available = 0, position = 0;
        foreach (var entry in LogPage.All)
        {
            if (!Includes(entry)) continue;
            available++;
            if (entry == p) position = available;
        }
        Page(found ? p.Title : "Ship's log", found ?
            $"{p.Type}    /    {VoyageRoute.Regions[p.Region]}    /    Stop {p.Stop}" : "LOGBOOK",p.Region);
        ShowSea(overlay);
        Color shade = Navy;
        shade.a = 0.86f;
        Bar(panel, 860, 302, 90, shade);
        Bar(panel, 828, 2, 239, Teal);
        if (found)
        {
            ProgressData.Mark(p.Stop, ProgressData.Seen);
            RefreshLogLink();
            if (expanded) ProgressData.Mark(p.Stop, ProgressData.Read);
            Label(panel,expanded ? p.Copy : p.Copy.Split('.')[0] + ".",128,34,824,true);
            if (expanded && p.Source.Length > 0)
                Link(p.Source,0,-24,() => Application.OpenURL(p.Url),880);
            else if (p.Stop % 5 == 0)
                Label(panel,VoyageRoute.At(p.Stop).Prompt + "   /   Port seal earned",-24,28);
            else if (ProgressData.Has(p.Stop, ProgressData.Distinction))
                Label(panel,"Bonus goal complete",-24,30);
        }
        else
        {
            Label(panel, filter == 0 ? "Clear your first stop to unlock a page." :
                "No pages in this filter yet.", 134, 36);
            Label(panel, filter == 0 ? "Return here after the round." :
                "Tap the filter below to change it.", 58, 31).color = Teal;
        }
        if (available > 1)
        {
            Link("PREV", -300, -125, () => Browse(-1));
            Link("NEXT", 300, -125, () => Browse(1));
        }
        string[] filters = { "All pages","Calm Waters","Deep Current","Storm Tide","Ocean facts","History","On deck" };
        var selector = Rect(panel, "Filter", 320, 108, 0, -125);
        Label(selector, found ? $"FILTER    /    {position} of {available}" : "FILTER", 21, 25, 320);
        Label(selector, filters[filter], -18, 32, 320).color = Teal;
        Tap(selector, () => { filter = (filter+1)%filters.Length; Browse(0); });
        if (found) Action(expanded ? "SHOW LESS" : "READ PAGE",-241,() => { expanded = !expanded; Draw(); },true);
        bool chartOpen = ProgressData.GetUnlockedLevel() >= 8;
        if (echo) Link("LIGHTHOUSE ECHO",chartOpen ? -214 : 0,-364,() => { Close(); echo.Open(); },420);
        if (chartOpen) Link("CHART THE CHANNEL",214,-364,Chart,420);
        Link(ProgressData.Stories ? "MAP STORIES   ON" : "MAP STORIES   OFF",0,-460,() =>
        {
            ProgressData.Stories = !ProgressData.Stories;
            if (echo) echo.ShowMarker(ProgressData.Stories);
            RefreshLogLink();
            Draw();
        },600);
        Action("LEVEL MAP",-582,Close);
    }
}
