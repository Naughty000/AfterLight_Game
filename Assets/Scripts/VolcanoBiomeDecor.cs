using System.Collections.Generic;
using UnityEngine;

// Spawns volcanic scenery when biome shape == Volcano.
public class VolcanoBiomeDecor : MonoBehaviour
{
    class Item { public Transform root; public float speed; }
    class Ember { public Transform t; public SpriteRenderer sr; public float rise; public float phase; }

    readonly List<Item> items = new List<Item>();
    readonly List<Ember> embers = new List<Ember>();
    readonly List<SpriteRenderer> lavaPools = new List<SpriteRenderer>();
    SpriteRenderer groundLava;
    const float Left = -16f, WrapWidth = 32f, GroundTop = -3f;
    BiomeShape lastShape;

    void Start() { Rebuild(); }

    void Update()
    {
        var shape = BiomeManager.Instance != null && BiomeManager.Instance.Current != null
            ? BiomeManager.Instance.Current.shape : BiomeShape.City;
        if (shape != lastShape) Rebuild();
        if (lastShape != BiomeShape.Volcano) return;

        bool playing = GameManager.Instance != null && GameManager.Instance.IsPlaying;
        float gameSpeed = playing && DifficultyManager.Instance != null ? DifficultyManager.Instance.GameSpeed : 0.6f;
        float dt = playing ? Time.deltaTime : Time.unscaledDeltaTime;

        // Scroll scenery
        foreach (var it in items)
        {
            if (it.root == null) continue;
            Vector3 p = it.root.position;
            p.x -= gameSpeed * it.speed * dt;
            if (p.x < Left) p.x += WrapWidth;
            it.root.position = p;
        }

        // Lava pool pulse
        float t = Time.time;
        foreach (var lp in lavaPools)
        {
            if (lp == null) continue;
            float p = 0.75f + 0.25f * Mathf.Sin(t * 1.5f + lp.transform.position.x);
            lp.color = new Color(1f, 0.45f + 0.2f * p, 0.1f, 0.85f);
        }

        // Rising embers
        foreach (var e in embers)
        {
            if (e.t == null) continue;
            Vector3 p = e.t.position;
            p.y += e.rise * dt;
            p.x -= gameSpeed * 0.5f * dt + Mathf.Sin(t * 3f + e.phase) * 0.4f * dt;
            if (p.y > 6f)
            {
                p.y = -3f;
                p.x = Random.Range(-14f, 14f);
            }
            if (p.x < Left) p.x += WrapWidth;
            e.t.position = p;

            var c = e.sr.color;
            c.a = 0.6f + 0.4f * Mathf.Abs(Mathf.Sin(t * 5f + e.phase));
            e.sr.color = c;
        }
    }

    void Rebuild()
    {
        foreach (var it in items) if (it.root != null) Destroy(it.root.gameObject);
        items.Clear();
        foreach (var e in embers) if (e.t != null) Destroy(e.t.gameObject);
        embers.Clear();
        lavaPools.Clear();
        if (groundLava != null) Destroy(groundLava.gameObject);
        groundLava = null;

        var shape = BiomeManager.Instance != null && BiomeManager.Instance.Current != null
            ? BiomeManager.Instance.Current.shape : BiomeShape.City;
        lastShape = shape;
        if (shape != BiomeShape.Volcano) return;

        var b = BiomeManager.Instance.Current;

        // Distant jagged cliffs
        SpawnCliffRow(6, 5.0f, 8.0f, b.farDay, -45, 0.08f, false);
        // Mid cliffs with lava cracks
        SpawnCliffRow(5, 3.2f, 5.4f, b.midDay, -35, 0.22f, true);
        // Near jagged rocks + lava pools
        SpawnRockRow(6, b.nearDay, -25, 0.55f);
        // Foreground dark silhouettes
        SpawnForeground(b.foreDay);

        // Glowing lava ground strip
        groundLava = Art.Box("LavaGround", new Vector2(0f, GroundTop + 0.08f),
                             new Vector2(60f, 0.35f), new Color(1f, 0.35f, 0.1f, 0.9f), 1).GetComponent<SpriteRenderer>();

        // Rising embers
        for (int i = 0; i < 40; i++)
        {
            var pos = new Vector2(Random.Range(-14f, 14f), Random.Range(-3f, 5f));
            var go = Art.Box("Ember", pos, new Vector2(0.10f, 0.10f),
                             new Color(1f, 0.55f, 0.15f, 0.9f), 20);
            embers.Add(new Ember
            {
                t = go.transform,
                sr = go.GetComponent<SpriteRenderer>(),
                rise = Random.Range(1.2f, 2.6f),
                phase = Random.value * 6.28f
            });
        }
    }

    void SpawnCliffRow(int count, float minH, float maxH, Color color, int order, float speed, bool cracks)
    {
        float step = WrapWidth / count;
        for (int i = 0; i < count; i++)
        {
            float h = Random.Range(minH, maxH);
            float cx = Left + i * step + Random.Range(-step * 0.2f, step * 0.2f);
            var root = new GameObject("Cliff").transform;
            root.position = new Vector3(cx, GroundTop, 0f);
            root.SetParent(transform, false);
            var item = new Item { root = root, speed = speed };

            // 3-tier jagged pyramid
            Part(root, new Vector2(0f, h * 0.25f), new Vector2(h * 0.70f, h * 0.5f), color, order);
            Part(root, new Vector2(Random.Range(-0.2f, 0.2f), h * 0.58f), new Vector2(h * 0.45f, h * 0.34f), color * 1.15f, order);
            Part(root, new Vector2(Random.Range(-0.1f, 0.1f), h * 0.85f), new Vector2(h * 0.22f, h * 0.28f), color * 1.3f, order);

            if (cracks)
            {
                // Glowing lava crack down the side
                Part(root, new Vector2(Random.Range(-h * 0.15f, h * 0.15f), h * 0.4f),
                     new Vector2(0.08f, h * 0.55f), new Color(1f, 0.45f, 0.12f, 0.95f), order + 1);

                // Tiny ember at the peak
                if (Random.value < 0.5f)
                    Part(root, new Vector2(0f, h * 1.0f), new Vector2(0.14f, 0.14f),
                         new Color(1f, 0.65f, 0.2f, 0.9f), order + 2);
            }
            items.Add(item);
        }
    }

    void SpawnRockRow(int count, Color color, int order, float speed)
    {
        float step = WrapWidth / count;
        for (int i = 0; i < count; i++)
        {
            float cx = Left + i * step + Random.Range(-step * 0.2f, step * 0.2f);
            var root = new GameObject("Rock").transform;
            root.position = new Vector3(cx, GroundTop, 0f);
            root.SetParent(transform, false);
            var item = new Item { root = root, speed = speed };

            float w = Random.Range(1.4f, 2.4f), h = Random.Range(0.6f, 1.2f);
            // Jagged broken rock
            Part(root, new Vector2(0f, h * 0.45f), new Vector2(w, h * 0.9f), color, order);
            Part(root, new Vector2(-w * 0.2f, h * 1.0f), new Vector2(w * 0.35f, h * 0.45f), color * 1.15f, order);
            Part(root, new Vector2(w * 0.15f, h * 0.85f), new Vector2(w * 0.30f, h * 0.55f), color * 1.1f, order);

            // Lava pool — glowing rectangle in front of rock
            if (Random.value < 0.55f)
            {
                var pool = Art.Box("LavaPool", Vector2.zero,
                                   new Vector2(w * 0.9f, 0.18f),
                                   new Color(1f, 0.45f, 0.1f, 0.85f), order + 2);
                pool.transform.SetParent(root, false);
                pool.transform.localPosition = new Vector3(Random.Range(-w * 0.2f, w * 0.2f), 0.12f, 0f);
                lavaPools.Add(pool.GetComponent<SpriteRenderer>());
            }
            items.Add(item);
        }
    }

    void SpawnForeground(Color color)
    {
        for (int i = 0; i < 4; i++)
        {
            float cx = Left + i * (WrapWidth / 4f) + Random.Range(-1f, 1f);
            var root = new GameObject("Fg").transform;
            root.position = new Vector3(cx, GroundTop + 0.1f, 0f);
            root.SetParent(transform, false);
            var item = new Item { root = root, speed = 0.85f };

            float w = Random.Range(1.4f, 2.4f), h = Random.Range(1.2f, 2.0f);
            // Tall jagged rock silhouette
            Part(root, new Vector2(0f, h * 0.35f), new Vector2(w, h * 0.7f), color, -14);
            Part(root, new Vector2(-w * 0.15f, h * 0.8f), new Vector2(w * 0.5f, h * 0.45f), color * 1.05f, -14);
            Part(root, new Vector2(w * 0.15f, h * 0.7f), new Vector2(w * 0.4f, h * 0.5f), color * 1.1f, -14);
            // Glowing crack
            Part(root, new Vector2(0f, h * 0.45f), new Vector2(0.06f, h * 0.45f),
                 new Color(1f, 0.45f, 0.15f, 0.85f), -13);
            items.Add(item);
        }
    }

    void Part(Transform parent, Vector2 pos, Vector2 size, Color color, int order)
    {
        var go = Art.Box("Part", Vector2.zero, size, color, order);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = new Vector3(pos.x, pos.y, 0f);
    }
}