using System.Collections.Generic;
using UnityEngine;

public static class CardDeck
{
    private const int IconCount = 8;
    private const int Compass = 1;
    private const int Shell = 4;
    private const int TreasureMap = 5;

    public static List<(int icon, int rotation)> Deal(int level, int pairCount)
    {
        var pool = new List<(int icon, int rotation)>();
        int step = level < 11 ? 360 : level < 13 ? 180 : 90;
        for (int icon = 0; icon < IconCount; icon++)
        {
            // These silhouettes overlap heavily after a half turn on small cards.
            bool fixedOrientation = icon == Compass || icon == Shell || icon == TreasureMap;
            for (int angle = 0; angle < 360; angle += fixedOrientation ? 360 : step)
                pool.Add((icon, angle));
        }

        if (pairCount > pool.Count)
            throw new System.ArgumentException($"Level {level} needs {pairCount} pairs, only {pool.Count} are distinct.");

        Shuffle(pool);
        var cards = pool.GetRange(0, pairCount);
        cards.AddRange(cards);
        Shuffle(cards);
        return cards;
    }

    private static void Shuffle(List<(int icon, int rotation)> cards)
    {
        for (int i = cards.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (cards[i], cards[j]) = (cards[j], cards[i]);
        }
    }
}
