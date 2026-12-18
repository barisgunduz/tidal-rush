public sealed class LogPage
{
    public const string Locale = "en";
    public const string Rights = "Original procedural artwork for Tidal Rush";
    public const string Review = "2026-12-18 / development review / publication pending";
    public readonly int Stop;
    public readonly string Title, Copy, Type, Topic, Source, Url;
    public string Id => "page." + VoyageRoute.At(Stop).Id;
    public int Region => VoyageRoute.At(Stop).Region;
    public string Activity => Stop == 3 ? "lighthouse.echo" : Stop == 8 ? "chart.channel" : null;
    public string Reward => Activity != null ? "stamp." + Activity : Stop % 5 == 0 ? "seal." + Id : null;
    public string Alt => "A sailboat near the light of " + VoyageRoute.Regions[Region];

    public LogPage(int stop, string title, string copy, string type = "TALE", string topic = "On deck",
        string source = "", string url = "")
    {
        Stop = stop;
        Title = title;
        Copy = copy;
        Type = type;
        Topic = topic;
        Source = source;
        Url = url;
    }

    public static readonly LogPage[] All =
    {
        new(1, "A broken lamp", "Mira packed a chart with one corner missing. The lamp broke before she could read the first line."),
        new(2, "The wet step", "The Moon and Sun both pull on our oceans. As the tide falls, a step hidden under water can come into view.",
            "FACT", "Ocean", "NOAA   /   What are tides?", "https://oceanservice.noaa.gov/facts/tides.html"),
        new(3, "The spare wick", "Mira found a wick in the lining of her coat. One small flame was enough to send a signal."),
        new(5, "The beacon", "Three lights answered across the bay. Mira left the lamp in the window for the next boat."),
        new(7, "A watch at sea", "In 1761 William Harrison took H4 on a trial voyage. He used the timekeeper to predict an earlier sighting of Madeira than the crew expected.",
            "HISTORY", "Time", "Royal Museums Greenwich   /   Longitude found", "https://www.rmg.co.uk/stories/time/harrisons-clocks-longitude-problem"),
        new(8, "A line of buoys", "The buoys made the same bend as the tear in the chart. Mira copied their path in the margin."),
        new(10, "The missing corner", "A folded scrap slipped out of the binding. The missing corner showed a harbor that Mira knew by heart."),
        new(12, "Wind on water", "Wind rubbing against the water surface creates many of the waves we see. A passing wave carries energy.",
            "FACT", "Ocean", "NOAA   /   Why does the ocean have waves?", "https://oceanservice.noaa.gov/facts/wavesinocean.html"),
        new(15, "A light for Mira", "A little boat was waiting at the dock. Its crew had kept the light burning all this time. Mira drew them into the last corner of her chart."),
        new(16, "Another sail", "The little boat had friends beyond the bay. Mira took a new wick and set out to meet them."),
        new(20, "Twin lights", "Mira shared the flame with the keeper of the inlet. Two lamps shone where there had been one."),
        new(21, "On the quay", "A row of empty hooks hung by the door. Each one belonged to a boat still out at sea."),
        new(25, "A trail of lights", "One by one the distant boats lit their lamps. The curve of the channel appeared again."),
        new(26, "Shelter", "In the lee of the island, Mira counted the sails. Just one was missing."),
        new(30, "Every boat is home", "A small sail rose behind the last wave. Back at the quay, Mira hung the last lamp on its hook and closed the book.")
    };
}
