using System.Collections.Generic;
using UnityEngine;

public class IceBiomeDecor : MonoBehaviour
{
    class Item { public Transform root; public float speed; }
    class Flake { public Transform t; public SpriteRenderer sr; public float fall; public float phase; }

    readonly List<Item> items = new List<Item>();
    readonly List<Flake> flakes = new List<Flake>();
    SpriteRenderer groundSnow;
    const float Left = -16f, WrapWidth = 32f, GroundTop = -3f;
    BiomeShape lastShape;

    void Start() { Rebuild(); }

    void Update()
    {
        var shape = BiomeManager.Instance != null && BiomeManager.Instance.Current != null
            ? BiomeManager.Instance.Current.shape : BiomeShape.City;
        if (shape != lastShape) Rebuild();
        if (lastShape != BiomeShape.Ice) return;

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

        foreach (var f in flakes)
        {
            if (f.t == null) continue;
            Vector3 p = f.t.position;
            p.y -= f.fall * dt;
            p.x -= gameSpeed * 0.35f * dt + Mathf.Sin(Time.time + f.phase) * 0.4f * dt;
            if (p.y < -5f) { p.y = 6f; p.x = Random.Range(-14f, 14f); }
            if (p.x < Left) p.x += WrapWidth;
            f.t.position = p;
        }
    }

    void Rebuild()
    {
        foreach (var it in items) if (it.root != null) Destroy(it.root.gameObject);
        items.Clear();
        foreach (var f in flakes) if (f.t != null) Destroy(f.t.gameObject);
        flakes.Clear();
        if (groundSnow != null) Destroy(groundSnow.gameObject);
        groundSnow = null;

        var shape = BiomeManager.Instance != null && BiomeManager.Instance.Current != null
            ? BiomeManager.Instance.Current.shape : BiomeShape.City;
        lastShape = shape;
        if (shape != BiomeShape.Ice) return;

        var b = BiomeManager.Instance.Current;

        SpawnPeakRow(6, 6.0f, 8.5f, b.farDay, -45, 0.08f, false);
        SpawnPeakRow(5, 3.6f, 5.6f, b.midDay, -35, 0.22f, true);
        SpawnDriftRow(6, b.nearDay, -25, 0.55f);
        SpawnForeground(b.foreDay);

        groundSnow = Art.Box("SnowGround", new Vector2(0f, GroundTop + 0.08f),
                             new Vector2(60f, 0.35f), new Color(0.85f, 0.95f, 1f, 1f), 1).GetComponent<SpriteRenderer>();

        for (int i = 0; i < 50; i++)
        {
            var pos = new Vector2(Random.Range(-14f, 14f), Random.Range(-3f, 5f));
            var go = Art.Box("Flake", pos, new Vector2(0.09f, 0.09f), new Color(1f, 1f, 1f, 0.75f), 20);
            flakes.Add(new Flake { t = go.transform, sr = go.GetComponent<SpriteRenderer>(), fall = Random.Range(1.8f, 3.2f), phase = Random.value * 6.28f });
        }
    }

    void SpawnPeakRow(int count, float minH, float maxH, Color color, int order, float speed, bool snowCap)
    {
        float step = WrapWidth / count;
        for (int i = 0; i < count; i++)
        {
            float h = Random.Range(minH, maxH);
            float cx = Left + i * step + Random.Range(-step * 0.2f, step * 0.2f);
            var root = new GameObject("Peak").transform;
            root.position = new Vector3(cx, GroundTop, 0f);
            root.SetParent(transform, false);
            var item = new Item { root = root, speed = speed };

            Part(root, new Vector2(0f, h * 0.25f), new Vector2(h * 0.75f, h * 0.5f), color, order);
            Part(root, new Vector2(0f, h * 0.58f), new Vector2(h * 0.50f, h * 0.34f), color * 1.1f, order);
            Part(root, new Vector2(0f, h * 0.85f), new Vector2(h * 0.28f, h * 0.28f), color * 1.2f, order);

            if (snowCap)
            {
                Part(root, new Vector2(0f, h * 0.95f), new Vector2(h * 0.30f, h * 0.12f), new Color(1f, 1f, 1f, 0.95f), order + 1);
                Part(root, new Vector2(-h * 0.15f, h * 0.6f), new Vector2(h * 0.12f, h * 0.3f), new Color(1f, 1f, 1f, 0.85f), order + 1);
            }

            Part(root, new Vector2(0f, h * 1.08f), new Vector2(0.08f, 0.32f), new Color(0.85f, 0.95f, 1f, 0.9f), order + 2);

            items.Add(item);
        }
    }

    void SpawnDriftRow(int count, Color color, int order, float speed)
    {
        float step = WrapWidth / count;
        for (int i = 0; i < count; i++)
        {
            float cx = Left + i * step + Random.Range(-step * 0.2f, step * 0.2f);
            var root = new GameObject("Drift").transform;
            root.position = new Vector3(cx, GroundTop, 0f);
            root.SetParent(transform, false);
            var item = new Item { root = root, speed = speed };

            float w = Random.Range(2.5f, 3.5f), h = Random.Range(0.7f, 1.1f);
            Part(root, new Vector2(0f, h * 0.5f), new Vector2(w, h), color, order);
            Part(root, new Vector2(-w * 0.2f, h * 0.95f), new Vector2(w * 0.5f, h * 0.5f), color * 1.15f, order);

            if (Random.value < 0.5f)
            {
                Part(root, new Vector2(Random.Range(-w * 0.3f, w * 0.3f), h + 0.25f),
                     new Vector2(0.5f, 0.5f), new Color(0.85f, 0.95f, 1f, 0.9f), order + 1);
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

            float w = Random.Range(1.4f, 2.2f), h = Random.Range(1.4f, 2.2f);
            Part(root, new Vector2(0f, h * 0.3f), new Vector2(w, h * 0.6f), color, -14);
            Part(root, new Vector2(0f, h * 0.75f), new Vector2(w * 0.55f, h * 0.4f), color * 1.05f, -14);
            Part(root, new Vector2(0f, h * 1.05f), new Vector2(0.08f, 0.4f), new Color(0.9f, 0.95f, 1f, 0.8f), -13);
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