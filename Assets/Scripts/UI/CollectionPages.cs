using UnityEngine;
using UnityEngine.UI;

public sealed partial class VoyageBook
{
    private int preview, recordGroup;
    private ProgressSummary progress;

    private void OpenCollection()
    {
        progress = ProgressData.GetSummary();
        preview = ProgressData.EquippedBack;
        recordGroup = (ProgressData.GetUnlockedLevel() - 1) / 5;
        Backs();
    }

    private void Tabs(string title, int region = 0, bool harbor = false)
    {
        Page(title, $"COLLECTION     /     {progress.TotalStars} of {progress.MaxStars} stars", region, harbor);
        Link("BACKS",-286,-425,Backs);
        Link("BADGES",0,-425,Badges);
        Link("RECORDS",286,-425,Records);
        Action("LEVEL MAP",-570,Close);
    }

    private void Picture(Transform parent, Sprite sprite, Color color, float size)
    {
        var img = Rect(parent,"Art",size,size,0,0).gameObject.AddComponent<Image>();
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
        Tabs(style.Name);
        var art = CardBacks.Instance;
        var sample = Rect(panel,"Preview",310,310,0,251);
        Picture(sample,art.Card,style.Paper,310);
        Picture(sample,art.Emblem(preview),style.Ink,189);
        Label(panel,active ? "Equipped" : owned ? "Unlocked" :
            $"Locked    /    {style.Stars} stars needed    /    {style.Stars - progress.TotalStars} to go",42,34).color = Teal;

        for (int i = 0; i < backs.Length; i++)
        {
            int id = i;
            var tile = Rect(panel,"Back" + id,160,188,(id-2)*169,-114);
            var icon = Rect(tile,"Swatch",119,119,0,22);
            if (preview == id) Picture(icon,art.Card,Teal,134);
            Picture(icon,art.Card,backs[id].Paper,120);
            Picture(icon,art.Emblem(id),backs[id].Ink,73);
            Label(tile,ProgressData.EquippedBack == id ? "IN USE" :
                ProgressData.OwnsBack(id) ? "OPEN" : backs[id].Stars + " stars",-67,25,159);
            Tap(tile,() => { preview = id; Backs(); });
        }
        if (owned && !active)
            Action("EQUIP",-287,() => { if (ProgressData.EquipBack(preview)) Backs(); },true);
        else Label(panel,active ? "Choose a card to preview" : "Earn stars by replaying stops",-285,32);
    }

    private void Badges()
    {
        Tabs("Harbor badges",2,true);
        for (int i = 0; i < 6; i++)
        {
            int port = 5*(i+1);
            bool earned = ProgressData.HasSeal(port);
            int x = (i%3-1)*286;
            int y = 145 - i/3*216;
            var seal = Lamp(panel,i%3,x,y,143);
            seal.Lit = earned;
            seal.Stamped = true;
            seal.GetComponentInChildren<TMPro.TextMeshProUGUI>().gameObject.SetActive(false);
            seal.SetVerticesDirty();
            var caption = Rect(panel,"Port"+port,276,80,x,y-98);
            Label(caption,VoyageRoute.Regions[i%3],8,27,276);
            Label(caption,(earned ? "Earned at " : "Clear stop ")+port,-29,26,276).color = earned ? Teal : White;
        }
        Label(panel,ProgressData.EchoBest >= 0 ? $"Echo stamp    /    {ProgressData.EchoBest} replays" :
            "Complete Lighthouse Echo for the lamp",-286,29);
        Label(panel,ProgressData.ChartStars > 0 ? $"Chart stamp    /    {ProgressData.ChartStars} stars" :
            "Complete Chart the Channel for the buoys",-334,29);
    }

    private void Records()
    {
        int first = recordGroup*5+1;
        int count = (progress.LevelCount+4)/5;
        Tabs("Personal bests");
        Link("PREV",-303,385,() => { recordGroup = (recordGroup+count-1)%count; Records(); });
        Link("NEXT",303,385,() => { recordGroup = (recordGroup+1)%count; Records(); });
        Label(panel,VoyageRoute.Regions[recordGroup%3],385,34,320);
        void Cell(string value, int col, int y, bool accent = false)
        {
            int[] centers = { -340,-155,72,325 };
            var cell = Rect(panel,"Cell",215,72,centers[col],y);
            Label(cell,value,0,31,210).color = accent ? Teal : White;
        }
        string[] headings = { "Stop","Stars","Time","Moves" };
        for (int col = 0; col < 4; col++) Cell(headings[col],col,268,true);
        for (int i = 0; i < 5 && first+i <= progress.LevelCount; i++)
        {
            int stop = first+i;
            int y = 174-i*93;
            Cell(stop.ToString(),0,y);
            if (stop > ProgressData.GetUnlockedLevel())
            {
                Cell("Locked",1,y);
                continue;
            }
            int moves = ProgressData.GetBestMoves(stop);
            float time = ProgressData.GetBestTimeSeconds(stop);
            Cell(ProgressData.GetBestStars(stop)+" / 3",1,y,true);
            Cell(time > 0 ? $"{Mathf.Ceil(time*100)/100:0.00}s" : "N/A",2,y);
            Cell(moves > 0 ? moves.ToString() : "N/A",3,y);
        }
        Label(panel,first == 6 && ProgressData.GetUnlockedLevel() >= 8 ?
            $"Stop 8    /    Cards {ProgressData.GetMatchingStars(8)}    /    Chart {ProgressData.ChartStars} stars" :
            "Time and moves are separate matching records",-308,30);
    }
}
