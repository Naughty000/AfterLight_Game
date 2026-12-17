using UnityEngine;

// Phase 1B: loads all BiomeDefinition assets from Resources/Biomes,
// keeps the active one, and notifies subscribers when the biome changes.
public class BiomeManager : MonoBehaviour
{
    public static BiomeManager Instance { get; private set; }
    public static event System.Action<BiomeDefinition> BiomeChanged;

    BiomeDefinition[] biomes;
    BiomeDefinition current;

    public BiomeDefinition Current => current;
    public int MaxLevel => biomes != null ? biomes.Length : 0;

    public int[] AllowedObstacles
    {
        get
        {
            if (current != null && current.allowedObstacles != null && current.allowedObstacles.Length > 0)
                return current.allowedObstacles;
            return new[] { 0, 1, 2, 3, 4 };
        }
    }

    void Awake()
    {
        Instance = this;
        biomes = Resources.LoadAll<BiomeDefinition>("Biomes");
        System.Array.Sort(biomes, (a, b) => a.levelIndex.CompareTo(b.levelIndex));
        if (biomes.Length > 0) current = biomes[0];
    }

    public void SetForLevel(int levelIndex)
    {
        if (biomes == null || biomes.Length == 0) return;

        BiomeDefinition match = null;
        foreach (var b in biomes)
            if (b.levelIndex == levelIndex) { match = b; break; }

        if (match == null)
            match = biomes[Mathf.Clamp(levelIndex - 1, 0, biomes.Length - 1)];

        current = match;
        BiomeChanged?.Invoke(current);
    }
}