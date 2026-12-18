using System;
using UnityEngine;

public sealed class LevelCatalog : ScriptableObject
{
    [SerializeField] private LevelData[] levels;
    private static LevelCatalog instance;

    public static LevelCatalog Instance
    {
        get
        {
            if (instance == null)
            {
                var catalog = Resources.Load<LevelCatalog>("LevelCatalog");
                if (catalog == null)
                {
                    throw new InvalidOperationException("Missing Resources/LevelCatalog.asset.");
                }

                catalog.ValidateLevels();
                instance = catalog;
            }

            return instance;
        }
    }

    public int Count => levels.Length;

    public LevelData GetLevel(int number)
    {
        if (number < 1 || number > Count)
        {
            throw new ArgumentOutOfRangeException(nameof(number));
        }

        return levels[number - 1];
    }

    // Progress keys use one-based level numbers. Gaps would break sequential unlocks.
    private void ValidateLevels()
    {
        if (levels == null || levels.Length == 0)
        {
            throw new InvalidOperationException("LevelCatalog requires at least one level.");
        }

        VoyageRoute.Validate(Count);
        for (int i = 0; i < levels.Length; i++)
        {
            if (levels[i] == null || levels[i].levelNumber != i + 1)
            {
                throw new InvalidOperationException($"LevelCatalog slot {i} must reference level {i + 1}.");
            }
        }
    }
}
