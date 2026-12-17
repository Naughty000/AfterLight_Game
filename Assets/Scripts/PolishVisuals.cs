using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Part 2 polish: two-tone ground, vignette, god rays, player trail.
// Reads colours from BiomeManager.Current.
public class PolishVisuals : MonoBehaviour
{
    // -------- Ground --------
    SpriteRenderer groundTopStrip;
    SpriteRenderer groundSubStrip;
    readonly List<SpriteRenderer> groundSpecks = new List<SpriteRenderer>();
    readonly List<float> groundSpeckPhase = new List<float>();

    // -------- Vignette --------
    Image vignette;

    // -------- God rays --------
    class Ray { public Transform t; public SpriteRenderer sr; public float speed; public float phase; }
    readonly List<Ray> rays = new List<Ray>();

    // -------- Player trail --------
    class Trail { public Transform t; public SpriteRenderer sr; public float life; public float maxLife; }
    readonly List<Trail> trails = new List<Trail>();
    float trailTimer;
    Transform player;
    Vector3 lastPlayerPos;

    const float Left = -14f, WrapWidth = 28f, GroundTop = -3f;
    BiomeShape lastShape = (BiomeShape)(-1);

    BiomeDefinition Biome => BiomeManager.Instance != null ? BiomeManager.Instance.Current : null;
    BiomeShape CurrentShape => Biome != null ? Biome.shape : BiomeShape.City;

    void Start() { Rebuild(); }

    void Update()
    {
        if (CurrentShape != lastShape) Rebuild();
        if (player == null && PlayerController.Instance != null)
            player = PlayerController.Instance.transform;

        bool playing = GameManager.Instance != null && GameManager.Instance.IsPlaying;
        float speed = playing && DifficultyManager.Instance != null ? DifficultyManager.Instance.GameSpeed : 0.6f;
        float dt = Time.deltaTime;
        float time = Time.time;

        // ---- Ground speckles scroll + twinkle ----
        for (int i = 0; i < groundSpecks.Count; i++)
        {
            var sr = groundSpecks[i];
            if (sr == null) continue;
            Vector3 p = sr.transform.position;
            p.x -= speed * 1.15f * dt;   // slightly faster than the world → parallax
            if (p.x < Left) p.x += WrapWidth;
            sr.transform.position = p;

            Color c = sr.color;
            c.a = 0.25f + 0.20f * Mathf.Sin(time * 2.5f + groundSpeckPhase[i]);
            sr.color = c;
        }

        // ---- God rays drift ----
        foreach (var r in rays)
        {
            if (r.t == null || r.sr == null) continue;
            Vector3 p = r.t.position;
            p.x -= speed * 0.15f * dt;   // very slow drift → reads as "light"
            if (p.x < Left - 3f) p.x += WrapWidth + 6f;
            r.t.position = p;

            Color c = r.sr.color;
            c.a = 0.10f + 0.06f * Mathf.Sin(time * 0.7f + r.phase);
            r.sr.color = c;
        }

        // ---- Player afterimage trail ----
        if (playing && player != null)
        {
            trailTimer -= dt;
            if (trailTimer <= 0f)
            {
                trailTimer = 0.035f;
                SpawnTrail();
            }
        }

        for (int i = trails.Count - 1; i >= 0; i--)
        {
            var t = trails[i];
            if (t.t == null || t.sr == null) { trails.RemoveAt(i); continue; }
            t.life -= dt;
            float k = Mathf.Clamp01(t.life / t.maxLife);
            Color c = t.sr.color;
            c.a = k * 0.55f;
            t.sr.color = c;
            if (t.life <= 0f)
            {
                Destroy(t.t.gameObject);
                trails.RemoveAt(i);
            }
        }
    }

    // ================== REBUILD ON BIOME CHANGE ==================

    void Rebuild()
    {
        // Destroy old ground strips / specks
        if (groundTopStrip != null) Destroy(groundTopStrip.gameObject);
        if (groundSubStrip != null) Destroy(groundSubStrip.gameObject);
        foreach (var g in groundSpecks) if (g != null) Destroy(g.gameObject);
        groundSpecks.Clear();
        groundSpeckPhase.Clear();

        // Destroy old rays
        foreach (var r in rays) if (r.t != null) Destroy(r.t.gameObject);
        rays.Clear();

        // Destroy vignette (rebuild at the end)
        if (vignette != null) Destroy(vignette.gameObject);
        vignette = null;

        lastShape = CurrentShape;

        var b = Biome;
        Color topCol = b != null ? b.groundColor : new Color(0.10f, 0.08f, 0.16f);
        // darker underside for depth
        Color subCol = new Color(topCol.r * 0.45f, topCol.g * 0.45f, topCol.b * 0.45f, 1f);

        // ===== TWO-TONE GROUND =====
        // Top strip sits just on top of the ground collider so it visually reads as the biome's surface.
        groundTopStrip = Art.Box("GroundTopStrip", new Vector2(0f, GroundTop + 0.05f),
                                 new Vector2(60f, 0.15f), topCol, 2).GetComponent<SpriteRenderer>();

        // Underside — a slightly darker band 0.15 units below the top strip
        groundSubStrip = Art.Box("GroundSubStrip", new Vector2(0f, GroundTop - 0.10f),
                                 new Vector2(60f, 0.20f), subCol, 1).GetComponent<SpriteRenderer>();

        // Biome-coloured speckles scattered on top (grass clumps, sand grains, snow bits, embers)
        Color speckCol = b != null ? b.ambientParticle : new Color(1f, 1f, 1f, 0.4f);
        speckCol.a = 0.35f;
        for (int i = 0; i < 40; i++)
        {
            float sx = Random.Range(Left, Left + WrapWidth);
            float sy = GroundTop + Random.Range(0.0f, 0.10f);
            float sw = Random.Range(0.06f, 0.14f), sh = Random.Range(0.03f, 0.06f);
            var go = Art.Box("GroundSpeck", new Vector2(sx, sy), new Vector2(sw, sh), speckCol, 3);
            groundSpecks.Add(go.GetComponent<SpriteRenderer>());
            groundSpeckPhase.Add(Random.value * 6.28f);
        }

        // ===== VIGNETTE =====
        BuildVignette();

        // ===== GOD RAYS =====
        BuildGodRays(speckCol);
    }

    void BuildVignette()
    {
        // Full-screen soft-dark corners — cheap and moody.
        var canvasGO = new GameObject("PolishVignetteCanvas", typeof(Canvas), typeof(CanvasScaler));
        canvasGO.transform.SetParent(transform, false);
        var c = canvasGO.GetComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = 40;
        var s = canvasGO.GetComponent<CanvasScaler>();
        s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        s.referenceResolution = new Vector2(1280, 720);
        s.matchWidthOrHeight = 0.5f;

        var imgGO = new GameObject("VignetteImage", typeof(RectTransform), typeof(Image));
        imgGO.transform.SetParent(canvasGO.transform, false);
        var r = imgGO.GetComponent<RectTransform>();
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
        r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;

        var img = imgGO.GetComponent<Image>();
        img.sprite = SoftVignetteSprite();
        img.color = new Color(0f, 0f, 0f, 1f);
        img.raycastTarget = false;
        vignette = img;
    }

    static Sprite vignetteSprite;
    static Sprite SoftVignetteSprite()
    {
        if (vignetteSprite != null) return vignetteSprite;
        const int n = 128;
        var tex = new Texture2D(n, n);
        tex.wrapMode = TextureWrapMode.Clamp;
        for (int x = 0; x < n; x++)
            for (int y = 0; y < n; y++)
            {
                float dx = (x + 0.5f) / n * 2f - 1f;
                float dy = (y + 0.5f) / n * 2f - 1f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01((d - 0.55f) * 2.0f);   // 0 at centre, 1 at edges
                                                               // edge falloff
                a = Mathf.Pow(a, 1.5f) * 0.75f;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        tex.Apply();
        vignetteSprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
        return vignetteSprite;
    }

    void BuildGodRays(Color tintCol)
    {
        // Diagonal soft light beams drifting slowly in the upper background.
        Color rayCol = new Color(1f, 1f, 1f, 0.10f);
        if (Biome != null)
        {
            Color nc = Biome.horizonGlow;
            rayCol = new Color(nc.r, nc.g, nc.b, 0.14f);
        }

        for (int i = 0; i < 4; i++)
        {
            float rx = Left + 4f + i * 7f + Random.Range(-1.5f, 1.5f);
            float ry = 3.5f + Random.Range(-0.5f, 0.8f);
            // Ray is a tall thin quad rotated slightly — approximate with a stretched box
            var go = Art.Box("GodRay", new Vector2(rx, ry),
                             new Vector2(0.9f, 7f), rayCol, -75);
            var t = go.transform;
            t.SetParent(transform, false);
            t.rotation = Quaternion.Euler(0f, 0f, 22f);   // lean the beam

            rays.Add(new Ray
            {
                t = t,
                sr = go.GetComponent<SpriteRenderer>(),
                speed = 0.15f,
                phase = Random.value * 6.28f
            });
        }
    }

    void SpawnTrail()
    {
        if (player == null) return;
        Color baseCol = new Color(0.35f, 1f, 1f, 0.55f);
        if (PlayerHealth.Instance != null && PlayerHealth.Instance.Lives == 1)
            baseCol = new Color(1f, 0.35f, 0.35f, 0.55f);   // red trail on last life

        var go = Art.Box("TrailDot", player.position, new Vector2(0.18f, 0.18f), baseCol, 2);
        go.transform.SetParent(transform, false);

        trails.Add(new Trail
        {
            t = go.transform,
            sr = go.GetComponent<SpriteRenderer>(),
            life = 0.35f,
            maxLife = 0.35f
        });
    }
}