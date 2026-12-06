using System.Collections.Generic;
using UnityEngine;

public static class MeleeMouseFactory
{
    private static readonly Dictionary<string, MeleeMouseStats> cache =
        new Dictionary<string, MeleeMouseStats>();

    // Returns the shared stats for a type. Creates them only the first time.
    public static MeleeMouseStats Get(string typeName)
    {
        if (cache.TryGetValue(typeName, out MeleeMouseStats stats))
        {
            return stats;
        }

        stats = CreateStats(typeName);
        cache.Add(typeName, stats);
        return stats;
    }

    // All values for each type are defined here.
    // Change a value here and every mouse of that type updates.
    private static MeleeMouseStats CreateStats(string typeName)
    {
        if (typeName == "Melee")
        {
            return new MeleeMouseStats(maxLife: 3, speed: 2f);
        }

        Debug.LogWarning($"MeleeMouseFactory: no stats for '{typeName}', using defaults.");
        return new MeleeMouseStats(maxLife: 1, speed: 1f);
    }
}

