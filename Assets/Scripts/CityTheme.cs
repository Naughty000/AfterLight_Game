using System.Collections.Generic;
using UnityEngine;

public class CityTheme : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init() { new GameObject("CityTheme", typeof(CityTheme)); }

    class Building { public Transform root; public SpriteRenderer body; public float depth; public int row; }
    class Window { public SpriteRenderer sr; public float phase; public bool lit; public Color baseColor; }
    class Firefly { public Transform t; public SpriteRenderer sr; public Vector2 home, offset; public float phase; }

    readonly List<Building> buildings = new List<Building>();
    readonly List<Window> windows = new List<Window>();
    readonly List<Firefly> flies = new List<Firefly>();

    SpriteRenderer neon;
    SpriteRenderer horizonBand;
    Color flashColor;
    float flash;

    const float Left = -14f, Width = 28f, GroundTop = -3f;
    BiomeDefinition Biome => BiomeManager.Instance != null ? BiomeManager.Instance.Current : null;
    BiomeShape CurrentShape => Biome != null ? Biome.shape : BiomeShape.City;

    Color RowDay(int row)
    {
        var b = Biome;
        if (b == null) return new Color(0.20f, 0.24f, 0.42f);
        return row == 0 ? b.farDay : row == 1 ? b.midDay : row == 2 ? b.nearDay : b.foreDay;
    }

    Color RowNight(int row)
    {
        var b = Biome;
        if (b == null) return new Color(0.10f, 0.12f, 0.22f);
        return row == 0 ? b.farNight : row == 1 ? b.midNight : row == 2 ? b.nearNight : b.foreNight;
    }

    void Start() { BuildAll(); }

    void BuildAll()
    {
        if (CurrentShape == BiomeShape.City)
        {
            CreateRow(0, 0.06f, -50, 16, 2.8f, 5.2f, false);
            CreateRow(1, 0.18f, -40, 13, 2.0f, 4.4f, true);
            CreateRow(2, 0.40f, -30, 11, 1.6f, 3.4f, true);
            CreateRow(3, 0.75f, -20, 9, 0.8f, 1.9f, false);
        }

        var b0 = Biome;
        Color neonCol = b0 != null ? b0.neonLine : new Color(0.2f, 1f, 1f);
        neon = Art.Box("Neon", new Vector2(0f, GroundTop - 0.04f), new Vector2(60f, 0.10f),
                       new Color(neonCol.r, neonCol.g, neonCol.b, 0.9f), 2).GetComponent<SpriteRenderer>();

        Color hg = b0 != null ? b0.horizonGlow : new Color(1f, 0.55f, 0.25f);
        horizonBand = Art.Box("HorizonBand", new Vector2(0f, GroundTop + 0.35f), new Vector2(60f, 0.6f),
                              new Color(hg.r, hg.g, hg.b, 0f), -55).GetComponent<SpriteRenderer>();

        Color amb = b0 != null ? b0.ambientParticle : new Color(1f, 0.95f, 0.4f, 0.6f);
        for (int i = 0; i < 18; i++)
        {
            var home = new Vector2(Random.Range(-9f, 9f), Random.Range(-2f, 2.5f));
            var go = Art.CircleBox("Ambient", home, Vector2.one * 0.10f, amb, -2);
            flies.Add(new Firefly { t = go.transform, sr = go.GetComponent<SpriteRenderer>(), home = home, phase = Random.value * 10f });
        }
    }

    void CreateRow(int row, float depth, int order, int count, float minH, float maxH, bool lights)
    {
        float step = Width / count;
        Color rowDay = RowDay(row);

        for (int i = 0; i < count; i++)
        {
            float h = Random.Range(minH, maxH), w = step * Random.Range(0.75f, 0.98f);
            var root = new GameObject("Building").transform;
            root.position = new Vector3(Left + i * step, GroundTop, 0f);
            root.SetParent(transform, false);

            var body = Art.Box("Body", Vector2.zero, new Vector2(w, h), rowDay, order);
            body.transform.SetParent(root, false);
            body.transform.localPosition = new Vector3(0f, h / 2f, 0f);
            buildings.Add(new Building { root = root, body = body.GetComponent<SpriteRenderer>(), depth = depth, row = row });

            float roll = Random.value;
            if (roll < 0.4f)
            {
                var antenna = Art.Box("Antenna", Vector2.zero, new Vector2(0.06f, 0.7f), rowDay * 0.9f, order);
                antenna.transform.SetParent(root, false);
                antenna.transform.localPosition = new Vector3(Random.Range(-w * 0.3f, w * 0.3f), h + 0.35f, 0f);
                var tip = Art.Box("Tip", Vector2.zero, new Vector2(0.1f, 0.1f), new Color(1f, 0.3f, 0.3f, 0.9f), order + 2);
                tip.transform.SetParent(root, false);
                tip.transform.localPosition = new Vector3(antenna.transform.localPosition.x, h + 0.75f, 0f);
            }
            else if (roll < 0.65f)
            {
                var tower = Art.Box("Tower", Vector2.zero, new Vector2(w * 0.35f, 0.4f), rowDay * 1.15f, order);
                tower.transform.SetParent(root, false);
                tower.transform.localPosition = new Vector3(Random.Range(-w * 0.2f, w * 0.2f), h + 0.2f, 0f);
            }

            if (!lights) continue;

            var b = Biome;
            Color warm = b != null ? b.windowWarm : new Color(1f, 0.85f, 0.45f);
            Color cool = b != null ? b.windowCool : new Color(0.7f, 0.85f, 1f);

            for (float y = 0.35f; y < h - 0.25f; y += 0.42f)
                for (float x = -w / 2f + 0.25f; x < w / 2f - 0.15f; x += 0.38f)
                {
                    bool lit = Random.value < 0.62f;
                    Color c = Random.value < 0.7f ? warm : cool;
                    var win = Art.Box("Win", Vector2.zero, new Vector2(0.16f, 0.24f),
                                      lit ? new Color(c.r, c.g, c.b, 0.9f) : new Color(0.05f, 0.06f, 0.12f, 0.8f),
                                      order + 1);
                    win.transform.SetParent(root, false);
                    win.transform.localPosition = new Vector3(x, y, 0f);
                    windows.Add(new Window { sr = win.GetComponent<SpriteRenderer>(), phase = Random.value * 6f, lit = lit, baseColor = c });
                }
        }
    }

    void OnEnable()
    {
        GameEvents.EnergyCollected += OnEnergy;
        GameEvents.NearMiss += OnNearMiss;
        GameEvents.LifeLost += OnHit;
        BiomeManager.BiomeChanged += OnBiomeChanged;
    }
    void OnDisable()
    {
        GameEvents.EnergyCollected -= OnEnergy;
        GameEvents.NearMiss -= OnNearMiss;
        GameEvents.LifeLost -= OnHit;
        BiomeManager.BiomeChanged -= OnBiomeChanged;
    }

    void OnEnergy() { Flash(new Color(1f, 0.85f, 0.2f)); }
    void OnNearMiss() { Flash(Color.white); }
    void OnHit(int l) { Flash(new Color(1f, 0.15f, 0.2f)); }
    void Flash(Color c) { flashColor = c; flash = 1f; }

    void OnBiomeChanged(BiomeDefinition b)
    {
        foreach (var bld in buildings) if (bld.root != null) Destroy(bld.root.gameObject);
        buildings.Clear();
        windows.Clear();
        foreach (var f in flies) if (f.t != null) Destroy(f.t.gameObject);
        flies.Clear();
        if (neon != null) Destroy(neon.gameObject); neon = null;
        if (horizonBand != null) Destroy(horizonBand.gameObject); horizonBand = null;
        BuildAll();
    }

    void Update()
    {
        bool playing = GameManager.Instance != null && GameManager.Instance.IsPlaying;
        float speed = playing && DifficultyManager.Instance != null ? DifficultyManager.Instance.GameSpeed : 0.6f;
        float dt = Time.unscaledDeltaTime * (playing ? Time.timeScale : 1f);
        float time = Time.unscaledTime;
        float night = DayNightController.NightAmount;
        flash = Mathf.MoveTowards(flash, 0f, dt * 2f);

        foreach (var b in buildings)
        {
            if (b.root == null) continue;
            Vector3 p = b.root.position;
            p.x -= speed * b.depth * dt;
            if (p.x < Left) p.x += Width;
            b.root.position = p;
            if (b.body != null) b.body.color = Color.Lerp(RowDay(b.row), RowNight(b.row), night);
        }

        foreach (var w in windows)
        {
            if (w == null || w.sr == null) continue;
            if (w.lit)
            {
                float twinkle = 0.75f + 0.25f * Mathf.Sin(time * 2.2f + w.phase);
                float alpha = Mathf.Lerp(0.15f, 0.95f, night) * twinkle;
                Color c = new Color(w.baseColor.r, w.baseColor.g, w.baseColor.b, alpha);
                c = Color.Lerp(c, flashColor, flash);
                w.sr.color = c;
            }
            else
                w.sr.color = new Color(0.05f, 0.06f, 0.12f, Mathf.Lerp(0.5f, 0.8f, night));
        }

        var biome = Biome;
        if (neon != null)
        {
            Color nc = biome != null ? biome.neonLine : Color.cyan;
            Color idle = Color.Lerp(nc, new Color(1f, 0.2f, 0.8f), Mathf.PingPong(time * 0.3f, 1f));
            neon.color = Color.Lerp(idle, flashColor, flash);
        }
        if (horizonBand != null && biome != null)
        {
            float band = Mathf.Sin(night * Mathf.PI);
            horizonBand.color = new Color(biome.horizonGlow.r, biome.horizonGlow.g, biome.horizonGlow.b, band * 0.35f);
        }

        Camera cam = Camera.main;
        Vector2 pointer = cam != null ? (Vector2)cam.ScreenToWorldPoint(Input.mousePosition) : Vector2.one * 999f;
        Color amb = biome != null ? biome.ambientParticle : new Color(1f, 0.95f, 0.4f, 0.6f);

        foreach (var f in flies)
        {
            if (f.t == null) continue;
            Vector2 pos = f.home + f.offset + new Vector2(Mathf.Sin(time + f.phase), Mathf.Cos(time * 1.3f + f.phase)) * 0.4f;
            Vector2 push = Repel(pos, pointer);
            if (PlayerController.Instance != null) push += Repel(pos, PlayerController.Instance.transform.position);
            f.offset = Vector2.Lerp(f.offset + push * 6f * Time.unscaledDeltaTime, Vector2.zero, Time.unscaledDeltaTime);
            f.t.position = pos;
            float alpha = (0.4f + 0.6f * Mathf.Abs(Mathf.Sin(time * 2f + f.phase))) * Mathf.Lerp(0.4f, 1f, night);
            f.sr.color = new Color(amb.r, amb.g, amb.b, alpha * amb.a);
        }
    }

    static Vector2 Repel(Vector2 pos, Vector2 from)
    {
        Vector2 away = pos - from;
        float d = away.magnitude;
        return d < 2f ? away.normalized * (2f - d) : Vector2.zero;
    }
}