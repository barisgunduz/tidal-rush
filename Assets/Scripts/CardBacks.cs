using UnityEngine;

// IDs are stored in saves. Keep the original compass at zero.
public sealed class CardBacks : ScriptableObject
{
    [SerializeField] private Sprite card;
    [SerializeField] private Sprite[] emblems;
    private static CardBacks instance;
    public static CardBacks Instance => instance ? instance : instance = Resources.Load<CardBacks>("CardBacks");
    public Sprite Card => card;
    public Sprite Emblem(int id) => emblems[id];

    public readonly struct Design
    {
        public readonly string Name;
        public readonly int Stars;
        public readonly Color32 Paper, Ink;

        public Design(string name, int stars, Color32 paper, Color32 ink)
        {
            Name = name;
            Stars = stars;
            Paper = paper;
            Ink = ink;
        }
    }

    private static readonly Color32 Teal = new(79,209,197,255);
    private static readonly Color32 White = new(232,236,244,255);
    private static readonly Color32 Slate = new(30,42,69,255);
    public static readonly Design[] Designs =
    {
        new("Compass", 0, Slate, new(139,147,167,148)),
        new("Ocean Wave", 15, new(28,95,79,255), White),
        new("Deep Sea", 35, new(16,38,64,255), Teal),
        new("Storm", 60, new(38,51,82,255), White),
        new("Golden Anchor", 90, Slate, Teal)
    };
}
