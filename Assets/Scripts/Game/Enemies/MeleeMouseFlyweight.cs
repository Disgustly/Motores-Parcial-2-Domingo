using System.Collections.Generic;
using UnityEngine;

// flyweight
public class MeleeMouseStats
{
    public readonly int MaxLife;
    public readonly float Speed;

    public MeleeMouseStats(int maxLife, float speed)
    {
        MaxLife = maxLife;
        Speed = speed;
    }
}

// factory
public static class MeleeMouseFactory
{
    private static readonly Dictionary<string, MeleeMouseStats> cache = new Dictionary<string, MeleeMouseStats>();


    public static MeleeMouseStats Get(string typeName)
    {

        //Esto reusa el asset si ya existe, si no lo crea y lo guarda en el cache

        if (cache.TryGetValue(typeName, out MeleeMouseStats stats))
        {

            return stats;
        }

        //Si no existe, lo crea y lo guarda en el cache
        stats = CreateStats(typeName);
        cache.Add(typeName, stats);
        return stats;
    }

    
 
    private static MeleeMouseStats CreateStats(string typeName)
    {
        if (typeName == "Melee")
        {                                                                     //Variables de todos los ratones

            return new MeleeMouseStats(maxLife: 3, speed: 2f);

        }

        Debug.LogWarning($"MeleeMouseFactory: no stats for '{typeName}', using defaults.");

        return new MeleeMouseStats(maxLife: 1, speed: 1f);
    }
}

