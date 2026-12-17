using System.Collections.Generic;
using UnityEngine;

public class DesertBiomeDecor : MonoBehaviour
{
    class Item { public Transform root; public float speed; }
    class SandGrain { public Transform t; public SpriteRenderer sr; public Vector2 home; public float phase; }

    readonly List<Item> items = new List<Item>();
    readonly List<SandGrain> grains = new List<SandGrain>();
    SpriteRenderer groundSand;
    const float Left = -16f, WrapWidth = 32f, GroundTop = -3f;
    BiomeShape lastShape;

    void Start() { Rebuild(); }

    void Update()
    {
        var shape = BiomeManager.Instance != null && BiomeManager.Instance.Current != null
            ? BiomeManager.Instance.Current.shape : BiomeShape.City;
        if (shape != lastShape) Rebuild();
        if (lastShape != BiomeShape.Desert) return;

        bool playing = GameManager.Instance != null && GameManager.Instance.IsPlaying;
        float gameSpeed = playing && DifficultyManager.Instance != null ? DifficultyManager.Instance.GameSpeed : 0.6f;
        float dt = playing ? Time.deltaTime : Time.unscaledDeltaTime;

        foreach (var it in items)
        {
            if (it.root == null) continue;
            Vector3 p = it.root.position;
            p.x -= gameSpeed * it.speed * dt;
            if (p.x < Left) p.x += WrapWidth;
            it.root.position = p;
        }

        float t = Time.time;
        foreach (var g in grains)
        {
            if (g.t == null) continue;
            Vector3 p = g.t.position;
            p.x -= (gameSpeed * 1.6f + 3f) * dt;
            p.y = g.home.y + Mathf.Sin(t * 2f + g.phase) * 0.15f;
            if (p.x < Left) p.x += WrapWidth;
            g.t.position = p;
            var c = g.sr.color;
            c.a = 0.4f + 0.4f * Mathf.Abs(Mathf.Sin(t * 3f + g.phase));
            g.sr.color = c;
        }
    }

    void Rebuild()
    {
        foreach (var it in items) if (it.root != null) Destroy(it.root.gameObject);
        items.Clear();
        foreach (var g in grains) if (g.t != null) Destroy(g.t.gameObject);
        grains.Clear();
        if (groundSand != null) Destroy(groundSand.gameObject);
        groundSand = null;

        var shape = BiomeManager.Instance != null && BiomeManager.Instance.Current != null
            ? BiomeManager.Instance.Current.shape : BiomeShape.City;
        lastShape = shape;
        if (shape != BiomeShape.Desert) return;

        var b = BiomeManager.Instance.Current;

        SpawnDuneRow(8, b.farDay, -45, 0.08f, true);
        SpawnDuneRow(6, b.midDay, -35, 0.22f, false);
        SpawnNearDunes(5, b.nearDay, -25, 0.55f);
        SpawnForeground(b.foreDay);

        groundSand = Art.Box("SandGround", new Vector2(0f, GroundTop + 0.08f),
                             new Vector2(60f, 0.35f), new Color(0.75f, 0.55f, 0.25f, 1f), 1).GetComponent<SpriteRenderer>();

        for (int i = 0; i < 40; i++)
        {
            var home = new Vector2(Random.Range(-14f, 14f), Random.Range(-2.5f, 3.5f));
            var go = Art.Box("Sand", home, new Vector2(0.08f, 0.05f),
                             new Color(1f, 0.9f, 0.65f, 0.55f), 4);
            grains.Add(new SandGrain { t = go.transform, sr = go.GetComponent<SpriteRenderer>(), home = home, phase = Random.value * 6.28f });
        }
    }

    void SpawnDuneRow(int count, Color color, int order, float speed, bool pyramids)
    {
        float step = WrapWidth / count;
        for (int i = 0; i < count; i++)
        {
            float cx = Left + i * step + Random.Range(-step * 0.15f, step * 0.15f);
            var root = new GameObject("Dune").transform;
            root.position = new Vector3(cx, GroundTop, 0f);
            root.SetParent(transform, false);
            var item = new Item { root = root, speed = speed };

            float w = Random.Range(4f, 6f), h = Random.Range(1.4f, 2.4f);
            Part(root, new Vector2(0f, h * 0.25f), new Vector2(w, h * 0.55f), color, order);
            Part(root, new Vector2(-w * 0.15f, h * 0.55f), new Vector2(w * 0.65f, h * 0.45f), color * 1.1f, order);
            Part(root, new Vector2(w * 0.20f, h * 0.50f), new Vector2(w * 0.55f, h * 0.40f), color * 1.05f, order);

            if (pyramids && Random.value < 0.55f)
            {
                float px = Random.Range(-step * 0.4f, step * 0.4f);
                float ph = Random.Range(2.4f, 3.4f);
                Part(root, new Vector2(px, ph * 0.25f), new Vector2(ph * 0.55f, ph * 0.5f), color * 0.85f, order + 1);
                Part(root, new Vector2(px, ph * 0.55f), new Vector2(ph * 0.30f, ph * 0.35f), color * 0.78f, order + 1);
                Part(root, new Vector2(px, ph * 0.78f), new Vector2(ph * 0.12f, ph * 0.15f), color * 0.72f, order + 1);
            }
            items.Add(item);
        }
    }

    void SpawnNearDunes(int count, Color color, int order, float speed)
    {
        float step = WrapWidth / count;
        for (int i = 0; i < count; i++)
        {
            float cx = Left + i * step + Random.Range(-step * 0.2f, step * 0.2f);
            var root = new GameObject("NearDune").transform;
            root.position = new Vector3(cx, GroundTop, 0f);
            root.SetParent(transform, false);
            var item = new Item { root = root, speed = speed };

            float w = Random.Range(2.6f, 3.6f), h = Random.Range(0.9f, 1.5f);
            Part(root, new Vector2(0f, h * 0.5f), new Vector2(w, h), color, order);

            float roll = Random.value;
            if (roll < 0.4f)
            {
                float ch = Random.Range(1.4f, 2.0f);
                Part(root, new Vector2(0f, ch * 0.5f), new Vector2(0.22f, ch), color * 1.25f, order + 1);
                Part(root, new Vector2(-0.35f, ch * 0.55f), new Vector2(0.5f, 0.14f), color * 1.25f, order + 1);
                Part(root, new Vector2(-0.45f, ch * 0.72f), new Vector2(0.14f, 0.5f), color * 1.25f, order + 1);
                Part(root, new Vector2(0.35f, ch * 0.42f), new Vector2(0.45f, 0.14f), color * 1.25f, order + 1);
                Part(root, new Vector2(0.45f, ch * 0.55f), new Vector2(0.14f, 0.45f), color * 1.25f, order + 1);
            }
            else if (roll < 0.7f)
            {
                Part(root, new Vector2(Random.Range(-0.3f, 0.3f), 0.4f), new Vector2(0.7f, 0.5f), color * 0.85f, order + 1);
                Part(root, new Vector2(Random.Range(-0.3f, 0.3f), 0.65f), new Vector2(0.45f, 0.35f), color * 0.78f, order + 1);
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

            float w = Random.Range(0.8f, 1.4f);
            for (int g = 0; g < 5; g++)
            {
                float gx = (g - 2) * w * 0.2f;
                Part(root, new Vector2(gx, 0.3f), new Vector2(0.06f, 0.6f), color * 1.1f, -14);
            }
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