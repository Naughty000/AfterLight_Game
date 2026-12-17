using System.Collections.Generic;
using UnityEngine;

// IMPROVEMENT 2 (fixed): Living biomes.
// Elements drawn at sorting orders 1-25 → visible above background.
public class LivingBiomes : MonoBehaviour
{
    BiomeShape lastShape = (BiomeShape)(-1);
    Transform activeRoot;

    // City
    class Car { public Transform t; public float speed; }
    readonly List<Car> cars = new List<Car>();

    // Jungle
    class Vine { public Transform t; public float phase; public float baseX; }
    readonly List<Vine> vines = new List<Vine>();

    // Desert
    class Tumbleweed { public Transform t; public float speed; public float spin; }
    readonly List<Tumbleweed> tumbleweeds = new List<Tumbleweed>();

    // Ice
    class SnowGust { public Transform t; public SpriteRenderer sr; public float speed; }
    readonly List<SnowGust> gusts = new List<SnowGust>();
    Transform auroraBand;

    // Volcano
    class LavaPool { public Transform t; public SpriteRenderer sr; public float phase; }
    readonly List<LavaPool> pools = new List<LavaPool>();
    float eruptionTimer;

    const float Left = -15f;
    const float WrapWidth = 30f;
    const float GroundTop = -3f;

    void OnEnable() { GameEvents.RunStarted += ResetRun; }
    void OnDisable() { GameEvents.RunStarted -= ResetRun; }
    void ResetRun() { eruptionTimer = 3f; }

    void Start() { Rebuild(); }

    void Update()
    {
        var shape = BiomeManager.Instance != null && BiomeManager.Instance.Current != null
            ? BiomeManager.Instance.Current.shape : BiomeShape.City;
        if (shape != lastShape) Rebuild();

        bool playing = GameManager.Instance != null && GameManager.Instance.IsPlaying;
        float speed = playing && DifficultyManager.Instance != null
            ? DifficultyManager.Instance.GameSpeed
            : 1.0f;
        float dt = playing ? Time.deltaTime : Time.unscaledDeltaTime;
        float time = Time.time;

        switch (lastShape)
        {
            case BiomeShape.City: UpdateCity(speed, dt, time); break;
            case BiomeShape.Jungle: UpdateJungle(speed, dt, time); break;
            case BiomeShape.Desert: UpdateDesert(speed, dt, time); break;
            case BiomeShape.Ice: UpdateIce(speed, dt, time); break;
            case BiomeShape.Volcano: UpdateVolcano(speed, dt, time); break;
        }
    }

    void Rebuild()
    {
        if (activeRoot != null) Destroy(activeRoot.gameObject);
        cars.Clear(); vines.Clear(); tumbleweeds.Clear(); gusts.Clear();
        pools.Clear(); auroraBand = null;
        eruptionTimer = 3f;

        var shape = BiomeManager.Instance != null && BiomeManager.Instance.Current != null
            ? BiomeManager.Instance.Current.shape : BiomeShape.City;
        lastShape = shape;

        activeRoot = new GameObject("LivingBiome_" + shape).transform;
        activeRoot.SetParent(transform, false);

        var b = BiomeManager.Instance != null ? BiomeManager.Instance.Current : null;

        switch (shape)
        {
            case BiomeShape.City: BuildCity(b); break;
            case BiomeShape.Jungle: BuildJungle(b); break;
            case BiomeShape.Desert: BuildDesert(b); break;
            case BiomeShape.Ice: BuildIce(b); break;
            case BiomeShape.Volcano: BuildVolcano(b); break;
        }
    }

    // ============================================================
    //  CITY — cars on a road behind the player
    // ============================================================
    void BuildCity(BiomeDefinition b)
    {
        // Road
        var road = Art.Box("Road", new Vector2(0f, -1.5f),
                           new Vector2(60f, 0.6f), new Color(0.10f, 0.10f, 0.15f, 0.95f), 1);
        road.transform.SetParent(activeRoot, false);

        for (int i = 0; i < 25; i++)
        {
            var dash = Art.Box("Dash", new Vector2(-14f + i * 1.2f, -1.5f),
                               new Vector2(0.5f, 0.06f), new Color(1f, 1f, 0.7f, 0.85f), 2);
            dash.transform.SetParent(activeRoot, false);
        }

        Color[] cols = {
            new Color(1f, 0.35f, 0.35f),   // red
            new Color(0.45f, 0.85f, 1f),   // cyan
            new Color(1f, 0.75f, 0.25f),   // yellow
            new Color(0.6f, 1f, 0.5f),     // green
        };

        for (int i = 0; i < 8; i++)
        {
            float x = Left + i * 3.8f;
            bool goingRight = i % 2 == 0;
            Color col = cols[i % cols.Length];
            float y = goingRight ? -1.4f : -1.9f;

            var body = Art.Box("Car", new Vector2(x, y),
                               new Vector2(1.5f, 0.55f), col, 3);
            body.transform.SetParent(activeRoot, false);

            var roof = Art.Box("Roof", Vector2.zero,
                               new Vector2(0.8f, 0.35f), col * 0.85f, 3);
            roof.transform.SetParent(body.transform, false);
            roof.transform.localPosition = new Vector3(0f, 0.32f, 0f);

            var wheel1 = Art.CircleBox("W1", Vector2.zero,
                                        new Vector2(0.28f, 0.28f), new Color(0.1f, 0.1f, 0.15f), 4);
            wheel1.transform.SetParent(body.transform, false);
            wheel1.transform.localPosition = new Vector3(-0.4f, -0.28f, 0f);

            var wheel2 = Art.CircleBox("W2", Vector2.zero,
                                        new Vector2(0.28f, 0.28f), new Color(0.1f, 0.1f, 0.15f), 4);
            wheel2.transform.SetParent(body.transform, false);
            wheel2.transform.localPosition = new Vector3(0.4f, -0.28f, 0f);

            var hl = Art.CircleBox("Headlight", Vector2.zero,
                                    new Vector2(0.28f, 0.28f), new Color(1f, 0.97f, 0.75f, 1f), 5);
            hl.transform.SetParent(body.transform, false);
            hl.transform.localPosition = new Vector3(goingRight ? 0.85f : -0.85f, 0.05f, 0f);

            cars.Add(new Car
            {
                t = body.transform,
                speed = (goingRight ? 1f : -1f) * Random.Range(4f, 10f)
            });
        }
    }

    void UpdateCity(float worldSpeed, float dt, float time)
    {
        foreach (var c in cars)
        {
            if (c.t == null) continue;
            c.t.position += Vector3.right * c.speed * dt;
            if (c.speed > 0 && c.t.position.x > 16f) c.t.position = new Vector3(-16f, c.t.position.y, 0f);
            if (c.speed < 0 && c.t.position.x < -16f) c.t.position = new Vector3(16f, c.t.position.y, 0f);
        }
    }

    // ============================================================
    //  JUNGLE — swaying vines
    // ============================================================
    void BuildJungle(BiomeDefinition b)
    {
        Color vineCol = new Color(0.30f, 0.75f, 0.20f);

        for (int i = 0; i < 10; i++)
        {
            float x = Left + i * 3f + Random.Range(-0.5f, 0.5f);
            float h = Random.Range(2.5f, 4f);
            float topY = 4.5f;

            var root = new GameObject("Vine").transform;
            root.SetParent(activeRoot, false);
            root.position = new Vector3(x, topY, 0f);

            var body = Art.Box("VineBody", Vector2.zero,
                               new Vector2(0.18f, h), vineCol, 3);
            body.transform.SetParent(root, false);
            body.transform.localPosition = new Vector3(0f, -h * 0.5f, 0f);

            var leaf = Art.CircleBox("Leaf", Vector2.zero,
                                     new Vector2(0.5f, 0.4f), vineCol * 1.2f, 4);
            leaf.transform.SetParent(root, false);
            leaf.transform.localPosition = new Vector3(0f, -h, 0f);

            var fruit = Art.CircleBox("Fruit", Vector2.zero,
                                       new Vector2(0.22f, 0.22f), new Color(1f, 0.4f, 0.3f), 5);
            fruit.transform.SetParent(root, false);
            fruit.transform.localPosition = new Vector3(0f, -h * 0.6f, 0f);

            vines.Add(new Vine
            {
                t = root,
                phase = Random.value * 6.28f,
                baseX = x
            });
        }
    }

    void UpdateJungle(float worldSpeed, float dt, float time)
    {
        foreach (var v in vines)
        {
            if (v.t == null) continue;

            float swing = Mathf.Sin(time * 2.5f + v.phase) * 12f;
            v.t.rotation = Quaternion.Euler(0f, 0f, swing);

            Vector3 p = v.t.position;
            p.x -= worldSpeed * 0.3f * dt;
            if (p.x < Left) p.x += WrapWidth;
            v.t.position = p;
        }
    }

    // ============================================================
    //  DESERT — tumbleweeds
    // ============================================================
    void BuildDesert(BiomeDefinition b)
    {
        Color twCol = new Color(0.75f, 0.55f, 0.25f);

        for (int i = 0; i < 5; i++)
        {
            float x = Left + i * 6f;
            float y = GroundTop + 0.5f;

            var body = Art.CircleBox("Tumbleweed", new Vector2(x, y),
                                      new Vector2(0.7f, 0.7f), twCol, 4);
            body.transform.SetParent(activeRoot, false);

            var spoke1 = Art.Box("S1", Vector2.zero, new Vector2(0.7f, 0.08f),
                                  twCol * 0.55f, 5);
            spoke1.transform.SetParent(body.transform, false);
            spoke1.transform.localPosition = Vector3.zero;

            var spoke2 = Art.Box("S2", Vector2.zero, new Vector2(0.08f, 0.7f),
                                  twCol * 0.55f, 5);
            spoke2.transform.SetParent(body.transform, false);
            spoke2.transform.localPosition = Vector3.zero;

            tumbleweeds.Add(new Tumbleweed
            {
                t = body.transform,
                speed = Random.Range(3f, 6f),
                spin = Random.Range(320f, 480f) * (Random.value < 0.5f ? 1f : -1f)
            });
        }
    }

    void UpdateDesert(float worldSpeed, float dt, float time)
    {
        foreach (var tw in tumbleweeds)
        {
            if (tw.t == null) continue;

            tw.t.position += Vector3.left * (worldSpeed * 0.7f + tw.speed) * dt;
            tw.t.Rotate(0f, 0f, tw.spin * dt);

            Vector3 p = tw.t.position;
            p.y = GroundTop + 0.5f + Mathf.Abs(Mathf.Sin(time * 5f + tw.speed)) * 0.2f;
            tw.t.position = p;

            if (p.x < Left) p.x += WrapWidth;
        }
    }

    // ============================================================
    //  ICE — snow gusts + aurora
    // ============================================================
    void BuildIce(BiomeDefinition b)
    {
        auroraBand = Art.Box("Aurora", new Vector2(0f, 3.0f),
                              new Vector2(28f, 1.0f),
                              new Color(0.3f, 1f, 0.65f, 0.25f), 2).transform;
        auroraBand.SetParent(activeRoot, false);

        for (int i = 0; i < 5; i++)
        {
            float y = Random.Range(-1f, 3.8f);
            var go = Art.Box("Gust", new Vector2(Left + i * 6f, y),
                             new Vector2(7f, 0.25f),
                             new Color(0.95f, 0.98f, 1f, 0.35f), 10);
            go.transform.SetParent(activeRoot, false);
            gusts.Add(new SnowGust
            {
                t = go.transform,
                sr = go.GetComponent<SpriteRenderer>(),
                speed = Random.Range(3f, 5f)
            });
        }
    }

    void UpdateIce(float worldSpeed, float dt, float time)
    {
        foreach (var g in gusts)
        {
            if (g.t == null) continue;
            g.t.position += Vector3.left * (g.speed + worldSpeed * 0.5f) * dt;
            if (g.t.position.x < Left - 4f)
                g.t.position = new Vector3(Left + WrapWidth + 4f, g.t.position.y, 0f);
        }

        if (auroraBand != null)
        {
            var sr = auroraBand.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                float w = Mathf.Sin(time * 0.8f) * 0.5f + 0.5f;
                sr.color = new Color(
                    Mathf.Lerp(0.3f, 0.7f, w),
                    Mathf.Lerp(1f, 0.95f, w),
                    Mathf.Lerp(0.65f, 0.95f, w),
                    0.18f + 0.20f * w);
            }
        }
    }

    // ============================================================
    //  VOLCANO — lava pools + eruptions
    // ============================================================
    void BuildVolcano(BiomeDefinition b)
    {
        for (int i = 0; i < 5; i++)
        {
            float x = Left + i * 6f;
            var pool = Art.Box("Pool", new Vector2(x, GroundTop + 0.05f),
                               new Vector2(2.4f, 0.16f), new Color(1f, 0.45f, 0.15f, 0.95f), 5);
            pool.transform.SetParent(activeRoot, false);
            pools.Add(new LavaPool
            {
                t = pool.transform,
                sr = pool.GetComponent<SpriteRenderer>(),
                phase = Random.value * 6.28f
            });
        }
    }

    void UpdateVolcano(float worldSpeed, float dt, float time)
    {
        foreach (var p in pools)
        {
            if (p.t == null) continue;
            Vector3 pos = p.t.position;
            pos.x -= worldSpeed * 0.6f * dt;
            if (pos.x < Left) pos.x += WrapWidth;
            p.t.position = pos;

            if (p.sr != null)
            {
                float pulse = 0.6f + 0.4f * Mathf.Sin(time * 3f + p.phase);
                p.sr.color = new Color(1f, 0.5f + 0.25f * pulse, 0.15f, 0.9f);
            }
        }

        bool playing = GameManager.Instance != null && GameManager.Instance.IsPlaying;
        if (!playing) return;

        eruptionTimer -= dt;
        if (eruptionTimer <= 0f)
        {
            eruptionTimer = Random.Range(2.5f, 4.5f);
            SpawnEruption();
        }
    }

    void SpawnEruption()
    {
        float x = Random.Range(-6f, 0f);
        int n = Random.Range(10, 15);

        for (int i = 0; i < n; i++)
        {
            var spark = Art.CircleBox("Spark",
                new Vector2(x + Random.Range(-0.5f, 0.5f), GroundTop + 0.1f),
                Vector2.one * 0.16f, new Color(1f, 0.65f, 0.25f, 1f), 25);
            spark.transform.SetParent(activeRoot, false);

            var rb = spark.AddComponent<Rigidbody2D>();
            rb.gravityScale = 1.2f;
            rb.linearVelocity = new Vector2(Random.Range(-4f, 4f), Random.Range(7f, 12f));

            Destroy(spark, 1.2f);
        }

        if (CameraShake.Instance != null) CameraShake.Instance.Shake();
    }
}