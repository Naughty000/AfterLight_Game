using System.Collections.Generic;
using UnityEngine;

// Spawns lush jungle foliage when biome shape == Jungle.
public class JungleBiomeDecor : MonoBehaviour
{
    class FoliageItem { public Transform root; public float speed; }
    class Leaf { public Transform t; public SpriteRenderer sr; public Vector2 home; public float phase; }

    readonly List<FoliageItem> items = new List<FoliageItem>();
    readonly List<Leaf> leaves = new List<Leaf>();
    SpriteRenderer groundMoss;

    const float Left = -16f;
    const float WrapWidth = 32f;
    const float GroundTop = -3f;
    BiomeShape lastShape;

    void Start() { Rebuild(); }

    void Update()
    {
        var shape = BiomeManager.Instance != null && BiomeManager.Instance.Current != null
            ? BiomeManager.Instance.Current.shape
            : BiomeShape.City;
        if (shape != lastShape) Rebuild();
        if (lastShape != BiomeShape.Jungle) return;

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
        foreach (var l in leaves)
        {
            if (l.t == null) continue;
            Vector3 p = l.t.position;
            p.x -= gameSpeed * 0.3f * dt;
            p.y = l.home.y + Mathf.Sin(t * 0.8f + l.phase) * 0.4f;
            if (p.x < Left) p.x += WrapWidth;
            l.t.position = p;
            var c = l.sr.color;
            c.a = 0.5f + 0.4f * Mathf.Abs(Mathf.Sin(t * 1.5f + l.phase));
            l.sr.color = c;
        }
    }

    void Rebuild()
    {
        foreach (var it in items) if (it.root != null) Destroy(it.root.gameObject);
        items.Clear();
        foreach (var l in leaves) if (l.t != null) Destroy(l.t.gameObject);
        leaves.Clear();
        if (groundMoss != null) Destroy(groundMoss.gameObject);
        groundMoss = null;

        var shape = BiomeManager.Instance != null && BiomeManager.Instance.Current != null
            ? BiomeManager.Instance.Current.shape : BiomeShape.City;
        lastShape = shape;
        if (shape != BiomeShape.Jungle) return;

        var b = BiomeManager.Instance.Current;

        // Background canopy trees (far)
        SpawnCanopyRow(8, 4.0f, 6.8f, b.farDay, -45, 0.08f, true);
        // Mid palm trees
        SpawnPalmRow(7, 2.6f, 4.6f, b.midDay, -35, 0.22f);
        // Near bushes with fronds
        SpawnBushRow(6, b.nearDay, -25, 0.55f);
        // Foreground dark silhouettes
        SpawnForeground(b.foreDay);

        // Mossy ground
        groundMoss = Art.Box("MossGround", new Vector2(0f, GroundTop + 0.08f),
                             new Vector2(60f, 0.35f), new Color(0.10f, 0.25f, 0.08f, 1f), 1).GetComponent<SpriteRenderer>();

        // Drifting leaves
        for (int i = 0; i < 22; i++)
        {
            var home = new Vector2(Random.Range(-14f, 14f), Random.Range(-2f, 4f));
            var go = Art.Box("Leaf", home, new Vector2(0.12f, 0.07f),
                             new Color(0.35f, 0.75f, 0.20f, 0.85f), -1);
            leaves.Add(new Leaf { t = go.transform, sr = go.GetComponent<SpriteRenderer>(), home = home, phase = Random.value * 6.28f });
        }
    }

    void SpawnCanopyRow(int count, float minH, float maxH, Color color, int order, float speed, bool bigCanopy)
    {
        float step = WrapWidth / count;
        for (int i = 0; i < count; i++)
        {
            float h = Random.Range(minH, maxH);
            float cx = Left + i * step + Random.Range(-step * 0.2f, step * 0.2f);
            var root = new GameObject("Canopy").transform;
            root.position = new Vector3(cx, GroundTop, 0f);
            root.SetParent(transform, false);
            var item = new FoliageItem { root = root, speed = speed };

            // Trunk
            float trunkW = bigCanopy ? 0.35f : 0.22f;
            Part(root, new Vector2(0f, h * 0.4f), new Vector2(trunkW, h * 0.8f), color * 0.6f, order);
            // Main canopy — 3 overlapping blobs to make a broccoli shape
            float cw = bigCanopy ? 2.6f : 1.8f;
            float ch = bigCanopy ? 1.6f : 1.1f;
            Part(root, new Vector2(0f, h * 0.85f + ch * 0.15f), new Vector2(cw, ch), color * 1.10f, order + 1);
            Part(root, new Vector2(-cw * 0.35f, h * 0.85f + ch * 0.25f), new Vector2(cw * 0.65f, ch * 0.75f), color * 1.20f, order + 1);
            Part(root, new Vector2(cw * 0.35f, h * 0.85f + ch * 0.20f), new Vector2(cw * 0.65f, ch * 0.75f), color * 1.05f, order + 1);
            Part(root, new Vector2(0f, h * 0.85f + ch * 0.80f), new Vector2(cw * 0.55f, ch * 0.55f), color * 1.25f, order + 1);

            // Hanging vines from canopy
            int vines = bigCanopy ? 3 : 1;
            for (int v = 0; v < vines; v++)
            {
                float vx = Random.Range(-cw * 0.4f, cw * 0.4f);
                float vh = Random.Range(h * 0.3f, h * 0.6f);
                Part(root, new Vector2(vx, h * 0.55f - vh * 0.5f), new Vector2(0.06f, vh), color * 0.9f, order - 1);
            }

            items.Add(item);
        }
    }

    void SpawnPalmRow(int count, float minH, float maxH, Color color, int order, float speed)
    {
        float step = WrapWidth / count;
        for (int i = 0; i < count; i++)
        {
            float h = Random.Range(minH, maxH);
            float cx = Left + i * step + Random.Range(-step * 0.25f, step * 0.25f);
            var root = new GameObject("Palm").transform;
            root.position = new Vector3(cx, GroundTop, 0f);
            root.SetParent(transform, false);
            var item = new FoliageItem { root = root, speed = speed };

            // Curved trunk (segmented)
            int segs = 5;
            float segH = h / segs;
            float lean = Random.Range(-0.4f, 0.4f);
            for (int s = 0; s < segs; s++)
            {
                float tx = lean * (s / (float)segs) * (s / (float)segs);
                Part(root, new Vector2(tx, segH * (s + 0.5f)), new Vector2(0.18f, segH * 1.05f), color * 0.7f, order);
            }
            float topX = lean, topY = h;

            // Palm fronds — 6 fronds radiating out
            for (int f = 0; f < 6; f++)
            {
                float angle = f * (360f / 6f) + Random.Range(-15f, 15f);
                float rad = angle * Mathf.Deg2Rad;
                Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad) * 0.7f);   // squashed vertically
                float frondLen = Random.Range(0.9f, 1.4f);
                Vector2 center = new Vector2(topX + dir.x * frondLen * 0.5f, topY + dir.y * frondLen * 0.5f);
                Vector2 frondSize = new Vector2(frondLen, 0.14f);
                Part(root, center, frondSize, color * 1.15f, order + 1);
            }
            // Coconuts under the crown
            Part(root, new Vector2(topX - 0.15f, topY - 0.15f), new Vector2(0.18f, 0.18f), color * 0.8f, order + 1);
            Part(root, new Vector2(topX + 0.15f, topY - 0.15f), new Vector2(0.18f, 0.18f), color * 0.8f, order + 1);

            items.Add(item);
        }
    }

    void SpawnBushRow(int count, Color color, int order, float speed)
    {
        float step = WrapWidth / count;
        for (int i = 0; i < count; i++)
        {
            float cx = Left + i * step + Random.Range(-step * 0.25f, step * 0.25f);
            var root = new GameObject("Bush").transform;
            root.position = new Vector3(cx, GroundTop, 0f);
            root.SetParent(transform, false);
            var item = new FoliageItem { root = root, speed = speed };

            float w = Random.Range(1.8f, 2.8f), h = Random.Range(0.7f, 1.2f);
            // Bush mound
            Part(root, new Vector2(0f, h * 0.4f), new Vector2(w, h), color, order);
            Part(root, new Vector2(-w * 0.28f, h * 0.7f), new Vector2(w * 0.55f, h * 0.65f), color * 1.15f, order + 1);
            Part(root, new Vector2(w * 0.28f, h * 0.7f), new Vector2(w * 0.55f, h * 0.65f), color * 1.10f, order + 1);

            // Upright fronds — 4 tall thin blades
            for (int f = 0; f < 4; f++)
            {
                float fx = (f - 1.5f) * w * 0.25f + Random.Range(-0.1f, 0.1f);
                float fh = Random.Range(0.5f, 0.9f);
                float tilt = (f - 1.5f) * 8f;
                Part(root, new Vector2(fx, h * 0.9f + fh * 0.4f),
                     new Vector2(0.10f, fh), Color.Lerp(color, Color.white, 0.15f), order + 2);
                // Rotated — can't easily rotate single box, use small offset
            }

            items.Add(item);
        }
    }

    void SpawnForeground(Color color)
    {
        // Dark close-to-camera silhouettes — big broad leaves
        for (int i = 0; i < 5; i++)
        {
            float cx = Left + i * (WrapWidth / 5f) + Random.Range(-1f, 1f);
            var root = new GameObject("Foreground").transform;
            root.position = new Vector3(cx, GroundTop + 0.1f, 0f);
            root.SetParent(transform, false);
            var item = new FoliageItem { root = root, speed = 0.85f };

            float w = Random.Range(1.2f, 2.0f), h = Random.Range(1.0f, 1.8f);
            // Big broad leaf cluster
            Part(root, new Vector2(0f, h * 0.45f), new Vector2(w, h), color, -15);
            Part(root, new Vector2(-w * 0.4f, h * 0.85f), new Vector2(w * 0.55f, 0.30f), color * 0.9f, -14);
            Part(root, new Vector2(w * 0.4f, h * 0.70f), new Vector2(w * 0.55f, 0.30f), color * 0.9f, -14);
            Part(root, new Vector2(0f, h * 1.0f), new Vector2(w * 0.30f, 0.35f), color * 1.05f, -14);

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