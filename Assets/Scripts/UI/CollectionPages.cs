using UnityEngine;
using UnityEngine.UI;

public sealed partial class VoyageBook
{
    private int preview, recordGroup;
    private ProgressSummary progress;
    private enum CollectionTab { Backs, Badges, Records }

    private void OpenCollection()
    {
        progress = ProgressData.GetSummary();
        preview = ProgressData.EquippedBack;
        recordGroup = (ProgressData.GetUnlockedLevel() - 1) / 5;
        Backs();
    }

    private void Tabs(string title, CollectionTab selected, int region = 0, bool harbor = false)
    {
        Page(title, $"COLLECTION     /     {progress.TotalStars} of {progress.MaxStars} stars", region, harbor);
        ShowSea(overlay);
        void Tab(CollectionTab tab, string title, UnityEngine.Events.UnityAction open)
        {
            int x = ((int)tab - 1) * 286;
            if (selected != tab)
            {
                Link(title, x, -425, open);
                return;
            }
            var current = Rect(panel, title, 270, 90, x, -425);
            Label(current, title, 0, 32, 270);
            Bar(current, 168, 5, -32, Teal);
        }
        Tab(CollectionTab.Backs, "BACKS", Backs);
        Tab(CollectionTab.Badges, "BADGES", Badges);
        Tab(CollectionTab.Records, "RECORDS", Records);
        Action("LEVEL MAP",-570,Close);
    }

    private static void Picture(Transform parent, Sprite sprite, Color color, float width, float height)
    {
        var img = Rect(parent,"Art",width,height,0,0).gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        img.raycastTarget = false;
    }

    private void Backs()
    {
        var backs = CardBacks.Designs;
        var style = backs[preview];
        bool owned = ProgressData.OwnsBack(preview);
        bool active = preview == ProgressData.EquippedBack;
        Tabs(style.Name, CollectionTab.Backs);
        var art = CardBacks.Instance;
        var sample = Rect(panel,"Preview",288,340,0,256);
        Picture(sample,art.Card,Teal,296,348);
        Picture(sample,art.Card,style.Paper,288,340);
        Picture(sample,art.Emblem(preview),style.Ink,180,180);
        string status = active ? "Equipped" : owned ? "Unlocked" :
            $"Locked    /    {progress.TotalStars} of {style.Stars} stars";
        Label(panel,status,34,34).color = Teal;

        for (int i = 0; i < backs.Length; i++)
        {
            int id = i;
            var tile = Rect(panel,"Back" + id,160,200,(id-2)*166,-120);
            var icon = Rect(tile,"Swatch",112,132,0,24);
            if (preview == id) Picture(icon,art.Card,Teal,126,146);
            Picture(icon,art.Card,backs[id].Paper,112,132);
            Picture(icon,art.Emblem(id),backs[id].Ink,73,73);
            Label(tile,ProgressData.EquippedBack == id ? "IN USE" :
                ProgressData.OwnsBack(id) ? "OWNED" : backs[id].Stars + " stars",-76,28,159)
                .color = preview == id ? Teal : White;
            Tap(tile,() => { preview = id; Backs(); });
        }
        if (!owned)
        {
            var track = Bar(panel, 630, 12, -258, CardBacks.Designs[0].Paper);
            float fill = track.rect.width * Mathf.Clamp01((float)progress.TotalStars / style.Stars);
            var earned = Bar(track, fill, 12, 0, Teal);
            earned.anchoredPosition = Vector2.left * ((track.rect.width - fill) / 2);
            int remaining = style.Stars - progress.TotalStars;
            Label(panel, remaining == 1 ? "1 more star to unlock" : $"{remaining} more stars to unlock", -311, 30);
        }
        else if (!active)
            Action("EQUIP",-287,() => { if (ProgressData.EquipBack(preview)) Backs(); },true);
        else Label(panel,"Choose a card to preview",-285,32);
    }

    private void Badges()
    {
        const int badgeCount = 6;
        int earnedCount = 0;
        for (int i = 1; i <= badgeCount; i++)
            if (ProgressData.HasSeal(i * 5)) earnedCount++;

        Tabs("Harbor badges", CollectionTab.Badges, 2, true);
        var harbor = panel.Find("Harbor");
        harbor.localScale = Vector3.one * 0.72f;
        harbor.localPosition = Vector3.up * 322;
        Label(panel, $"{earnedCount} of {badgeCount} earned", 430, 32).color = Teal;
        for (int i = 0; i < badgeCount; i++)
        {
            int port = 5*(i+1);
            bool earned = ProgressData.HasSeal(port);
            int x = (i%3-1)*286;
            int y = 158 - i/3*236;
            var badge = Rect(panel, "Port" + port, 276, 224, x, y - 40);
            var seal = Lamp(badge, i%3, 0, 40, earned ? 154 : 128);
            seal.Lit = earned;
            seal.Stamped = true;
            Label(badge, VoyageRoute.Regions[i%3], -54, 31, 276);
            Label(badge, (earned ? "Earned at " : "Clear stop ") + port, -93, 28, 276)
                .color = earned ? Teal : White;
        }
        Bar(panel, 760, 2, -250, Teal);
        int echoes = ProgressData.EchoBest;
        int stars = ProgressData.ChartStars;
        Label(panel, echoes >= 0 ? $"Echo stamp    /    {echoes} {(echoes == 1 ? "replay" : "replays")}" :
            "Complete Lighthouse Echo for the lamp", -290, 29).color = echoes >= 0 ? Teal : White;
        Label(panel, stars > 0 ? $"Chart stamp    /    {stars} {(stars == 1 ? "star" : "stars")}" :
            "Complete Chart the Channel for the buoys", -336, 29).color = stars > 0 ? Teal : White;
    }

    private void Records()
    {
        int first = recordGroup*5+1;
        int count = (progress.LevelCount+4)/5;
        Tabs("Personal bests",CollectionTab.Records);
        // Keep navigation legible where the lighthouse beam crosses the header.
        Color header = Navy;
        header.a = 0.88f;
        Bar(panel, 828, 112, 388, header);
        Link("PREV",-303,388,() => { recordGroup = (recordGroup+count-1)%count; Records(); });
        Link("NEXT",303,388,() => { recordGroup = (recordGroup+1)%count; Records(); });
        Label(panel,VoyageRoute.Regions[recordGroup%3],411,36,350);
        Label(panel, $"Stops {first} to {Mathf.Min(first + 4, progress.LevelCount)}", 362, 28, 320).color = Teal;
        int unlocked = ProgressData.GetUnlockedLevel();
        int[] centers = { -326, -141, 79, 312 };
        void Cell(string value, int col, int y, Color color, int size = 36)
        {
            var cell = Rect(panel, "Cell", 210, 72, centers[col], y);
            Label(cell, value, 0, size, 210).color = color;
        }
        string[] headings = { "STOP","STARS","TIME","MOVES" };
        for (int col = 0; col < 4; col++) Cell(headings[col], col, 282, Teal, 28);
        Bar(panel, 828, 3, 242, Teal);
        for (int i = 0; i < 5 && first+i <= progress.LevelCount; i++)
        {
            int stop = first+i;
            int y = 188-i*98;
            bool locked = stop > unlocked;
            Color shade = CardBacks.Designs[0].Paper;
            shade.a = locked ? 0.30f : 0.78f;
            Bar(panel, 828, 84, y, shade);
            Cell(stop.ToString(), 0, y, White);
            if (locked)
            {
                Cell("Locked", 1, y, White, 30);
                continue;
            }
            int moves = ProgressData.GetBestMoves(stop);
            float time = ProgressData.GetBestTimeSeconds(stop);
            Cell(ProgressData.GetBestStars(stop)+" / 3", 1, y, Teal);
            Cell(time > 0 ? $"{Mathf.Ceil(time*100)/100:0.00}s" : "N/A", 2, y, White);
            Cell(moves > 0 ? moves.ToString() : "N/A", 3, y, White);
        }
        if (first == 6 && unlocked >= 8)
            Label(panel, $"Stars at stop 8    /    Cards {ProgressData.GetMatchingStars(8)}    /    Chart {ProgressData.ChartStars}",
                -286, 29).color = Teal;
        Label(panel, "Best time and fewest moves are tracked separately", -334, 29);
    }
}
