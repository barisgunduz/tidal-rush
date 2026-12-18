using UnityEngine;

public enum Objective { Explore, Recall, Streak, Preview, Beacon, Rest, Search, Fork, Rehearse, Plan, Turn, Clean, Compass, Scout, Home }

public readonly struct VoyageStop
{
    public readonly string Id;
    public readonly Objective Goal;
    public readonly string Prompt;
    public readonly int Step;
    public readonly int Hints;
    public readonly int Region;
    public readonly string Ending;
    public bool Marked => Goal is Objective.Beacon or Objective.Search or Objective.Scout;
    public bool Preview => Goal is Objective.Preview or Objective.Plan or Objective.Home or Objective.Search;
    public bool Chain => Goal is Objective.Streak or Objective.Plan or Objective.Home;

    public VoyageStop(string id, Objective goal, string prompt, int step, int hints, int region, string ending = null)
    {
        Id = id;
        Goal = goal;
        Prompt = prompt;
        Step = step;
        Hints = hints;
        Region = region;
        Ending = ending;
    }
}

public static class VoyageRoute
{
    public static readonly string[] Regions = { "Calm Waters", "Deep Current", "Storm Tide" };
    // Numeric save slots are append-only. The return passage revisits each region.
    private static readonly VoyageStop[] Stops =
    {
        new("jetty", Objective.Explore, "Tap a card to start", 360, 3, 0),
        new("wake", Objective.Recall, "Try a hint to see a pair", 360, 3, 0),
        new("wick", Objective.Streak, "Try three clean pairs in a row", 360, 3, 0),
        new("shallows", Objective.Preview, "Remember the first two pairs", 360, 2, 0),
        new("beacon", Objective.Beacon, "Try the lit pair first", 360, 2, 0, "The harbor beacon is lit"),
        new("drift", Objective.Rest, "Set a personal best", 360, 2, 1),
        new("fragment", Objective.Search, "Find the first lit pair", 360, 1, 1),
        new("channel", Objective.Fork, "Match pairs across the channel", 360, 1, 1),
        new("soundings", Objective.Rehearse, "Plan your first three moves", 360, 1, 1),
        new("chart", Objective.Plan, "Plan three clean pairs", 360, 1, 1, "The lost chart is whole"),
        new("turn", Objective.Turn, "Match symbols and half turns", 180, 2, 2),
        new("watch", Objective.Clean, "Try without hints", 180, 1, 2),
        new("compass", Objective.Compass, "Look for quarter turns", 90, 2, 2),
        new("lookout", Objective.Scout, "Try the lit pair first", 90, 1, 2),
        new("home", Objective.Home, "Plan a streak with turns", 90, 1, 2, "Mira is home. A light still burns."),
        new("launch", Objective.Rest, "A short trip across the bay", 360, 2, 0),
        new("cove", Objective.Beacon, "Try the lit pair first", 360, 2, 0),
        new("inlet", Objective.Preview, "Study the half turns", 180, 2, 0),
        new("eddy", Objective.Clean, "Try without hints", 180, 1, 0),
        new("lantern", Objective.Plan, "Plan three clean pairs", 180, 1, 0, "The inlet shines again"),
        new("quay", Objective.Rest, "A quiet half turn", 180, 2, 1),
        new("strait", Objective.Search, "Find the first lit pair", 180, 2, 1),
        new("swell", Objective.Streak, "Link three clean pairs", 180, 1, 1),
        new("lagoon", Objective.Compass, "Look for quarter turns", 90, 2, 1),
        new("crossing", Objective.Search, "Track the first lit pair", 90, 2, 1, "The channel is marked"),
        new("shelter", Objective.Rest, "A short turn in sheltered water", 90, 2, 2),
        new("squall", Objective.Scout, "Try the lit pair first", 90, 2, 2),
        new("crest", Objective.Preview, "Plan around the quarter turns", 90, 1, 2),
        new("lee", Objective.Clean, "Try without hints", 90, 2, 2),
        new("fleet", Objective.Home, "Link three pairs with turns", 90, 1, 2, "Every boat is home")
    };

    public static VoyageStop At(int number) => Stops[number - 1];

    public static void Validate(int count)
    {
        var ids = new System.Collections.Generic.HashSet<string>();
        for (int i = 1; i <= count; i++)
            if (!ids.Add(At(i).Id)) throw new System.InvalidOperationException("Duplicate voyage ID");
    }
}
