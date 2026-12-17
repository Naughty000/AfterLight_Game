using System.Collections.Generic;
using UnityEngine;

public class SpawnFactory : MonoBehaviour
{
    public static SpawnFactory Instance { get; private set; }

    [Header("Spawn Position")]
    public float spawnX = 12f;
    public float groundTop = -3f;

    [Header("Spawn Chances (per wave)")]
    [Range(0f, 1f)] public float powerUpChance = 0.22f;
    [Range(0f, 1f)] public float energyChance = 0.85f;

    static readonly System.Type[] ObstacleTypes =
    {
        typeof(JumpOverObstacle),
        typeof(SlideUnderObstacle),
        typeof(DodgeAroundObstacle),
        typeof(FlyingEnemyObstacle),
        typeof(FallingHazardObstacle),
    };

    static readonly Color[] ObstacleGlowColors =
    {
        new Color(1f, 0.6f, 0.3f, 0.55f),
        new Color(1f, 0.9f, 0.2f, 0.55f),
        new Color(1f, 0.3f, 0.4f, 0.55f),
        new Color(0.8f, 0.4f, 1f, 0.60f),
        new Color(1f, 0.4f, 0.2f, 0.55f),
    };

    ObstacleData[] obstacleDefs;
    PowerUpData[] powerUpDefs;

    float timer;
    readonly List<GameObject> live = new List<GameObject>();

    System.Random rng;
    float NextFloat() => (float)rng.NextDouble();
    int NextInt(int min, int max) => rng.Next(min, max);

    void Awake()
    {
        Instance = this;
        Layers.SetupMatrix();

        obstacleDefs = Resources.LoadAll<ObstacleData>("Obstacles");
        System.Array.Sort(obstacleDefs, (a, b) => string.CompareOrdinal(a.name, b.name));

        powerUpDefs = Resources.LoadAll<PowerUpData>("PowerUps");
        System.Array.Sort(powerUpDefs, (a, b) => string.CompareOrdinal(a.name, b.name));
    }

    void OnEnable() { GameEvents.RunStarted += ResetRun; }
    void OnDisable() { GameEvents.RunStarted -= ResetRun; }

    void ResetRun()
    {
        foreach (var go in live) if (go != null) Destroy(go);
        live.Clear();
        timer = 1.2f;

        bool daily = ScoreManager.Instance != null && ScoreManager.Instance.IsDailyChallenge;
        rng = daily ? new System.Random(DailySeed.Today()) : new System.Random();
    }

    void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;
        var diff = DifficultyManager.Instance;

        timer -= Time.deltaTime * diff.SlowFactor;
        if (timer > 0f) return;
        timer = diff.SpawnInterval * (0.95f + NextFloat() * 0.35f);
        SpawnWave();
        live.RemoveAll(g => g == null);
    }

    void SpawnWave()
    {
        // Pick an obstacle from the biome's allowed list
        int[] allowed = BiomeManager.Instance != null
            ? BiomeManager.Instance.AllowedObstacles
            : new[] { 0, 1, 2, 3, 4 };

        int pick = allowed[NextInt(0, allowed.Length)];
        CreateObstacle(pick, spawnX);

        if (NextFloat() < energyChance) CreateEnergyGroup(spawnX + 6f);
        if (NextFloat() < powerUpChance) CreatePowerUp((PowerUpType)NextInt(0, 3), spawnX + 9.5f);
    }

    public GameObject CreateObstacle(int variant, float x)
    {
        variant = Mathf.Clamp(variant, 0, ObstacleTypes.Length - 1);
        ObstacleData data = obstacleDefs != null && obstacleDefs.Length > variant ? obstacleDefs[variant] : null;

        Vector2 size = data != null ? data.size : new Vector2(1f, 1f);
        string sprite = data != null ? data.spriteName : "crate";
        bool sky = data != null && data.spawnsAtSky;
        float y = sky ? 6f : groundTop + (data != null ? data.yOffsetFromGround : size.y / 2f);

        var go = Art.SpriteBox("Obstacle", new Vector2(x, y), size, Color.white, 2, sprite);
        go.layer = Layers.Obstacle;

        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        Vector2 spriteSize = go.GetComponent<SpriteRenderer>().sprite.bounds.size;
        col.size = Vector2.Scale(spriteSize, new Vector2(0.7f, 0.6f));

        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        go.AddComponent(ObstacleTypes[variant]);

        var glow = go.AddComponent<ObstacleGlow>();
        glow.Setup(ObstacleGlowColors[variant], 2.2f);

        live.Add(go);
        return go;
    }

    public void CreateEnergyGroup(float startX)
    {
        bool arc = NextFloat() < 0.5f;
        int n = arc ? 5 : 4;
        for (int i = 0; i < n; i++)
        {
            float y = groundTop + 0.5f;
            if (arc) y += 1.8f * Mathf.Sin(Mathf.PI * i / (n - 1));
            CreateEnergyCell(new Vector2(startX + i * 1.0f, y));
        }
    }

    GameObject CreateEnergyCell(Vector2 pos)
    {
        var go = Art.SpriteBox("EnergyCell", pos, new Vector2(0.45f, 0.45f), Color.white, 2, "energy");
        go.layer = Layers.Pickup;

        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1.5f, 1.5f);
        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        go.AddComponent<EnergyCell>();

        var glow = go.AddComponent<ObstacleGlow>();
        glow.Setup(new Color(1f, 0.85f, 0.2f, 0.5f), 1.2f);

        live.Add(go);
        return go;
    }

    public GameObject CreatePowerUp(PowerUpType type, float x)
    {
        PowerUpData data = null;
        if (powerUpDefs != null)
            foreach (var p in powerUpDefs)
                if (p != null && p.type == type) { data = p; break; }

        string sprite = data != null ? data.spriteName : "shield";

        var go = Art.SpriteBox("PowerUp_" + type, new Vector2(x, groundTop + 0.8f), new Vector2(0.7f, 0.7f), Color.white, 2, sprite);
        go.layer = Layers.Pickup;

        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1.3f, 1.3f);
        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        var p2 = go.AddComponent<PowerUpPickup>();
        p2.type = type;

        var glow = go.AddComponent<ObstacleGlow>();
        glow.Setup(new Color(0.5f, 1f, 1f, 0.55f), 1.6f);

        live.Add(go);
        return go;
    }
}