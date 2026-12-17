using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HurdleSkins : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init() { new GameObject("HurdleSkins", typeof(HurdleSkins)); }

    Image danger;

    void Start()
    {
        if (CameraShake.Instance == null && Camera.main != null)
            Camera.main.gameObject.AddComponent<CameraShake>();

        var canvas = new GameObject("DangerCanvas", typeof(Canvas));
        var c = canvas.GetComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = 50;

        var img = new GameObject("Vignette", typeof(Image));
        img.transform.SetParent(canvas.transform, false);
        var r = img.GetComponent<RectTransform>();
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
        r.offsetMin = r.offsetMax = Vector2.zero;
        danger = img.GetComponent<Image>();
        danger.sprite = Art2.Make("vignette", (u, v) => new Color(1f, 0f, 0f,
            Mathf.Clamp01((new Vector2(u - 0.5f, v - 0.5f).magnitude - 0.3f) * 2f)));
        danger.raycastTarget = false;
        danger.color = Color.clear;
    }

    void LateUpdate()
    {
        bool lastLife = GameManager.Instance != null && GameManager.Instance.IsPlaying
                        && PlayerHealth.Instance != null && PlayerHealth.Instance.Lives == 1;
        float beat = Mathf.Pow(Mathf.Abs(Mathf.Sin(Time.time * 4f)), 4f);
        danger.color = new Color(1f, 1f, 1f, lastLife ? 0.25f + 0.45f * beat : 0f);
    }

    public static Sprite SpriteFor(ObstacleKind kind, int frame)
    {
        BiomeShape shape = BiomeManager.Instance != null && BiomeManager.Instance.Current != null
            ? BiomeManager.Instance.Current.shape
            : BiomeShape.City;

        if (frame == 99) return Art2.Make("warning", WarningSign);

        string key = shape + "_" + kind + "_" + frame;

        switch (shape)
        {
            case BiomeShape.City:
                switch (kind)
                {
                    case ObstacleKind.JumpOver: return Art2.Make(key, Crate);
                    case ObstacleKind.SlideUnder: return Art2.Make(key, Beam);
                    case ObstacleKind.DodgeAround: return Art2.Make(key, Spikes);
                    case ObstacleKind.FlyingEnemy: return Art2.Make(key, (u, v) => Drone(u, v, frame));
                    case ObstacleKind.FallingHazard: return Art2.Make(key, Crate);
                    default: return Art2.Make(key, Crate);
                }

            case BiomeShape.Jungle:
                switch (kind)
                {
                    case ObstacleKind.JumpOver: return Art2.Make(key, Log);
                    case ObstacleKind.SlideUnder: return Art2.Make(key, Vine);
                    case ObstacleKind.DodgeAround: return Art2.Make(key, Thorns);
                    case ObstacleKind.FlyingEnemy: return Art2.Make(key, (u, v) => Bird(u, v, frame));
                    case ObstacleKind.FallingHazard: return Art2.Make(key, Coconut);
                    default: return Art2.Make(key, Log);
                }

            case BiomeShape.Desert:
                switch (kind)
                {
                    case ObstacleKind.JumpOver: return Art2.Make(key, Cactus);
                    case ObstacleKind.SlideUnder: return Art2.Make(key, Beam);
                    case ObstacleKind.DodgeAround: return Art2.Make(key, Cactus);   // was Spikes
                    case ObstacleKind.FlyingEnemy: return Art2.Make(key, (u, v) => Vulture(u, v, frame));
                    case ObstacleKind.FallingHazard: return Art2.Make(key, Meteor);
                    default: return Art2.Make(key, Cactus);
                }

            case BiomeShape.Ice:
                switch (kind)
                {
                    case ObstacleKind.JumpOver: return Art2.Make(key, IceBlock);
                    case ObstacleKind.SlideUnder: return Art2.Make(key, Icicle);
                    case ObstacleKind.DodgeAround: return Art2.Make(key, IceSpikes);
                    case ObstacleKind.FlyingEnemy: return Art2.Make(key, (u, v) => SnowDrone(u, v, frame));
                    case ObstacleKind.FallingHazard: return Art2.Make(key, IceBlock);
                    default: return Art2.Make(key, IceBlock);
                }

            case BiomeShape.Volcano:
                switch (kind)
                {
                    case ObstacleKind.JumpOver: return Art2.Make(key, LavaRock);
                    case ObstacleKind.SlideUnder: return Art2.Make(key, FireBeam);
                    case ObstacleKind.DodgeAround: return Art2.Make(key, LavaRock);  // was Spikes
                    case ObstacleKind.FlyingEnemy: return Art2.Make(key, (u, v) => FireDrone(u, v, frame));
                    case ObstacleKind.FallingHazard: return Art2.Make(key, Meteor);
                    default: return Art2.Make(key, LavaRock);
                }
        }
        return Art2.Make(key, Crate);
    }

    // Red triangle with "!" shown before a hurdle arrives
    static Color WarningSign(float u, float v)
    {
        if (v > 1f - Mathf.Abs(u - 0.5f) * 2f) return Color.clear;
        bool mark = Mathf.Abs(u - 0.5f) < 0.06f && ((v > 0.3f && v < 0.65f) || (v > 0.1f && v < 0.22f));
        return mark ? Color.white : new Color(1f, 0.2f, 0.15f);
    }

    static float D(float u, float v, float x, float y) => Vector2.Distance(new Vector2(u, v), new Vector2(x, y));

    // -------------------- CITY --------------------
    static Color Crate(float u, float v)
    {
        if (u < 0.08f || u > 0.92f || v < 0.08f || v > 0.92f) return new Color(0.4f, 0.25f, 0.12f);
        if (Mathf.Abs(u - v) < 0.05f || Mathf.Abs(u + v - 1f) < 0.05f) return new Color(0.55f, 0.35f, 0.18f);
        return new Color(0.75f, 0.5f, 0.25f);
    }

    static Color Beam(float u, float v)
    {
        if (v < 0.08f || v > 0.92f) return new Color(0.35f, 0.35f, 0.45f);
        return Mathf.Repeat(u * 6f + v * 1.5f, 1f) < 0.5f ? new Color(1f, 0.85f, 0.15f) : new Color(0.1f, 0.1f, 0.15f);
    }

    static Color Spikes(float u, float v)
    {
        if (v < 0.15f) return new Color(0.35f, 0.35f, 0.45f);
        float x = Mathf.Repeat(u * 5f, 1f);
        if (v - 0.15f > 0.85f * (1f - Mathf.Abs(x - 0.5f) * 2f)) return Color.clear;
        return x < 0.5f ? new Color(0.95f, 0.95f, 1f) : new Color(0.55f, 0.6f, 0.7f);
    }

    static Color Drone(float u, float v, int frame)
    {
        if (D(u, v, 0.5f, 0.45f) < 0.09f) return new Color(1f, 0.2f, 0.2f);
        if (D(u, v, 0.5f, 0.45f) < 0.27f) return new Color(0.35f, 0.38f, 0.46f);
        float blade = frame == 0 ? 0.18f : 0.07f;
        if (v > 0.72f && v < 0.79f && (Mathf.Abs(u - 0.2f) < blade || Mathf.Abs(u - 0.8f) < blade)) return Color.white;
        if (v > 0.5f && v < 0.75f && (Mathf.Abs(u - 0.2f) < 0.03f || Mathf.Abs(u - 0.8f) < 0.03f)) return Color.gray;
        if (v > 0.48f && v < 0.55f && u > 0.2f && u < 0.8f) return Color.gray;
        return Color.clear;
    }

    // -------------------- JUNGLE --------------------
    static Color Log(float u, float v)
    {
        float halfH = 0.28f;
        if (Mathf.Abs(v - 0.5f) > halfH) return Color.clear;
        if (u < 0.14f || u > 0.86f)
        {
            float cx = u < 0.5f ? 0.10f : 0.90f;
            float d = Vector2.Distance(new Vector2(u, v), new Vector2(cx, 0.5f));
            if (d > halfH + 0.02f) return Color.clear;
            float ring = Mathf.Sin(d * 40f) * 0.5f + 0.5f;
            return Color.Lerp(new Color(0.55f, 0.35f, 0.15f), new Color(0.35f, 0.20f, 0.08f), ring);
        }

        float bark = Mathf.PerlinNoise(u * 14f, v * 6f);
        Color wood = Color.Lerp(new Color(0.35f, 0.22f, 0.10f), new Color(0.55f, 0.35f, 0.15f), bark);
        if (Mathf.Repeat(u * 12f, 1f) < 0.12f) wood *= 0.65f;
        if (v > 0.55f && Mathf.PerlinNoise(u * 8f, v * 14f) > 0.55f)
            wood = Color.Lerp(wood, new Color(0.22f, 0.50f, 0.14f), 0.75f);
        if (v > 0.62f && Mathf.PerlinNoise(u * 20f, 1f) > 0.7f)
            wood = Color.Lerp(wood, new Color(0.45f, 0.75f, 0.25f), 0.6f);

        return wood;
    }

    static Color Vine(float u, float v)
    {
        float stalkL = Mathf.Abs(u - 0.30f);
        float stalkR = Mathf.Abs(u - 0.70f);
        bool onStalk = stalkL < 0.03f || stalkR < 0.03f;
        if (onStalk) return new Color(0.20f, 0.35f, 0.10f);

        float leafL = Mathf.Abs(u - 0.30f) * 5f;
        float leafR = Mathf.Abs(u - 0.70f) * 5f;
        float waveL = Mathf.Repeat(v * 6f + 0.3f, 1f);
        float waveR = Mathf.Repeat(v * 6f + 0.7f, 1f);
        if (leafL < 0.9f && waveL < 0.45f && waveL > 0.15f)
        {
            float d = Mathf.Abs(waveL - 0.30f) * 2f + leafL * 0.6f;
            if (d < 0.9f) return Color.Lerp(new Color(0.20f, 0.55f, 0.15f), new Color(0.45f, 0.85f, 0.25f), 1f - d);
        }
        if (leafR < 0.9f && waveR < 0.45f && waveR > 0.15f)
        {
            float d = Mathf.Abs(waveR - 0.30f) * 2f + leafR * 0.6f;
            if (d < 0.9f) return Color.Lerp(new Color(0.20f, 0.55f, 0.15f), new Color(0.45f, 0.85f, 0.25f), 1f - d);
        }
        return Color.clear;
    }

    static Color Thorns(float u, float v)
    {
        float mound = 1f - Mathf.Abs(u - 0.5f) * 2f;
        if (mound <= 0f) return Color.clear;
        float top = 0.15f + mound * 0.55f;
        if (v > top) return Color.clear;
        if (v < 0.08f) return new Color(0.10f, 0.15f, 0.05f);

        float n = Mathf.PerlinNoise(u * 12f, v * 12f);
        Color bush = Color.Lerp(new Color(0.15f, 0.35f, 0.10f), new Color(0.35f, 0.60f, 0.20f), n);

        if (v > top - 0.10f)
        {
            float spk = Mathf.Abs(Mathf.Sin(u * 38f));
            if (spk > 0.65f) return new Color(0.90f, 0.15f, 0.15f);
        }
        return bush;
    }

    static Color Bird(float u, float v, int frame)
    {
        float wingY = frame == 0 ? 0.72f : 0.28f;
        float dy = Mathf.Abs(v - wingY);

        if (D(u, v, 0.5f, 0.5f) < 0.13f) return new Color(0.20f, 0.12f, 0.06f);
        if (u < 0.45f && u > 0.10f && dy < 0.08f + (0.45f - u) * 0.10f)
            return new Color(0.30f, 0.18f, 0.10f);
        if (u > 0.55f && u < 0.90f && dy < 0.08f + (u - 0.55f) * 0.10f)
            return new Color(0.30f, 0.18f, 0.10f);
        if (u > 0.60f && u < 0.76f && Mathf.Abs(v - 0.5f) < 0.04f)
            return new Color(0.95f, 0.72f, 0.20f);
        if (D(u, v, 0.58f, 0.52f) < 0.025f) return Color.white;
        return Color.clear;
    }

    static Color Coconut(float u, float v)
    {
        float d = D(u, v, 0.5f, 0.55f);
        if (d > 0.42f) return Color.clear;
        float n = Mathf.PerlinNoise(u * 18f, v * 18f);
        Color body = Color.Lerp(new Color(0.25f, 0.15f, 0.05f), new Color(0.55f, 0.35f, 0.15f), n);
        if (d > 0.35f) body = new Color(0.15f, 0.08f, 0.03f);
        if (D(u, v, 0.35f, 0.68f) < 0.09f)
            body = Color.Lerp(body, new Color(0.90f, 0.75f, 0.50f), 0.5f);
        if (v > 0.85f && Mathf.Abs(u - 0.5f) < 0.15f && Mathf.Sin(u * 40f) > 0.2f)
            return new Color(0.20f, 0.12f, 0.05f);
        return body;
    }

    // -------------------- DESERT --------------------
    static Color Cactus(float u, float v)
    {
        float trunk = Mathf.Abs(u - 0.5f);
        float armL = Mathf.Abs(u - 0.22f);
        float armR = Mathf.Abs(u - 0.78f);

        bool inTrunk = trunk < 0.13f && v > 0.05f && v < 0.95f;
        bool inArmL = (Mathf.Abs(v - 0.45f) < 0.08f && u > 0.20f && u < 0.50f)
                     || (armL < 0.08f && v > 0.45f && v < 0.75f);
        bool inArmR = (Mathf.Abs(v - 0.60f) < 0.08f && u > 0.50f && u < 0.80f)
                     || (armR < 0.08f && v > 0.60f && v < 0.85f);

        if (!(inTrunk || inArmL || inArmR)) return Color.clear;

        float ridge = Mathf.Repeat((u - 0.5f) * 16f, 1f);
        Color green = new Color(0.24f, 0.62f, 0.22f);
        Color dark = new Color(0.14f, 0.38f, 0.12f);
        Color c = ridge < 0.25f ? dark : green;

        if (inTrunk && v > 0.88f) c = new Color(0.95f, 0.85f, 0.30f);

        if (inTrunk && trunk > 0.09f && Mathf.Repeat(v * 22f, 1f) < 0.25f)
            c = new Color(0.85f, 0.90f, 0.65f);

        return c;
    }

    static Color Vulture(float u, float v, int frame)
    {
        float wingY = frame == 0 ? 0.70f : 0.30f;

        if (D(u, v, 0.5f, 0.5f) < 0.14f) return new Color(0.18f, 0.12f, 0.06f);
        if (D(u, v, 0.62f, 0.56f) < 0.05f) return new Color(0.85f, 0.55f, 0.50f);
        if (u < 0.45f && u > 0.05f && Mathf.Abs(v - wingY) < 0.11f) return new Color(0.12f, 0.08f, 0.05f);
        if (u > 0.55f && u < 0.95f && Mathf.Abs(v - wingY) < 0.11f) return new Color(0.12f, 0.08f, 0.05f);
        if (u > 0.66f && u < 0.76f && Mathf.Abs(v - 0.55f) < 0.04f) return new Color(0.95f, 0.72f, 0.22f);
        return Color.clear;
    }

    static Color Meteor(float u, float v)
    {
        float d = D(u, v, 0.5f, 0.5f);
        if (d > 0.45f) return Color.clear;

        float n = Mathf.PerlinNoise(u * 10f, v * 10f + Time.time * 3f);
        if (d < 0.16f) return Color.Lerp(new Color(1f, 0.97f, 0.70f), new Color(1f, 0.80f, 0.35f), n);
        if (d < 0.28f) return Color.Lerp(new Color(1f, 0.55f, 0.20f), new Color(1f, 0.35f, 0.10f), n);
        return Color.Lerp(new Color(0.70f, 0.28f, 0.10f, 0.85f), new Color(0.30f, 0.15f, 0.08f, 0.55f), n);
    }

    // -------------------- ICE --------------------
    static Color IceBlock(float u, float v)
    {
        if (u < 0.1f || u > 0.9f || v < 0.1f || v > 0.9f) return new Color(0.5f, 0.85f, 1f);
        float shine = Mathf.PerlinNoise(u * 8f, v * 8f);
        return Color.Lerp(new Color(0.7f, 0.9f, 1f), new Color(1f, 1f, 1f), shine * 0.5f);
    }

    static Color Icicle(float u, float v)
    {
        float x = Mathf.Repeat(u * 3f, 1f);
        if (v > 0.9f - Mathf.Abs(x - 0.5f) * 1.8f) return new Color(0.85f, 0.95f, 1f);
        return Color.clear;
    }

    static Color IceSpikes(float u, float v)
    {
        if (v < 0.15f) return new Color(0.5f, 0.75f, 0.95f);
        float x = Mathf.Repeat(u * 4f, 1f);
        if (v - 0.15f > 0.85f * (1f - Mathf.Abs(x - 0.5f) * 2f)) return Color.clear;
        return new Color(0.8f, 0.95f, 1f);
    }

    static Color SnowDrone(float u, float v, int frame)
    {
        if (D(u, v, 0.5f, 0.45f) < 0.09f) return new Color(1f, 0.3f, 0.3f);
        if (D(u, v, 0.5f, 0.45f) < 0.27f) return new Color(0.85f, 0.95f, 1f);
        float blade = frame == 0 ? 0.18f : 0.07f;
        if (v > 0.72f && v < 0.79f && (Mathf.Abs(u - 0.2f) < blade || Mathf.Abs(u - 0.8f) < blade)) return Color.white;
        if (v > 0.5f && v < 0.75f && (Mathf.Abs(u - 0.2f) < 0.03f || Mathf.Abs(u - 0.8f) < 0.03f)) return Color.gray;
        return Color.clear;
    }

    // -------------------- VOLCANO --------------------
    static Color LavaRock(float u, float v)
    {
        float a = Mathf.Atan2(v - 0.5f, u - 0.5f);
        float edge = 0.43f + 0.05f * Mathf.Sin(a * 7f);
        if (D(u, v, 0.5f, 0.5f) > edge) return Color.clear;

        float n = Mathf.PerlinNoise(u * 8f, v * 8f);
        Color rock = Color.Lerp(new Color(0.18f, 0.08f, 0.06f), new Color(0.55f, 0.22f, 0.16f), n);

        float crack = Mathf.Abs(Mathf.PerlinNoise(u * 6f, v * 6f) - 0.5f);
        if (crack < 0.04f) rock = new Color(1f, 0.50f, 0.10f);
        else if (crack < 0.08f) rock = Color.Lerp(rock, new Color(1f, 0.65f, 0.20f), 0.6f);

        return rock;
    }

    static Color FireBeam(float u, float v)
    {
        if (v < 0.08f || v > 0.92f) return new Color(0.30f, 0.10f, 0.05f);
        float n = Mathf.PerlinNoise(u * 6f, v * 4f + Time.time * 2f);
        if (n > 0.65f) return new Color(1f, 0.90f, 0.30f);
        if (n > 0.45f) return new Color(1f, 0.55f, 0.15f);
        return new Color(0.85f, 0.25f, 0.08f);
    }

    static Color FireDrone(float u, float v, int frame)
    {
        if (D(u, v, 0.5f, 0.45f) < 0.10f) return new Color(1f, 1f, 0.30f);
        if (D(u, v, 0.5f, 0.45f) < 0.27f) return new Color(0.35f, 0.10f, 0.05f);
        float blade = frame == 0 ? 0.18f : 0.07f;
        if (v > 0.72f && v < 0.79f && (Mathf.Abs(u - 0.2f) < blade || Mathf.Abs(u - 0.8f) < blade))
            return new Color(1f, 0.55f, 0.20f);
        return Color.clear;
    }
}

static class Art2
{
    static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    // Bright rim with a dark edge, so hurdles stand out on light and dark backgrounds
    static void Outline(Texture2D tex)
    {
        const int n = 64;
        Color[] src = tex.GetPixels(), dst = (Color[])src.Clone();
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                if (src[y * n + x].a < 0.5f) continue;
                int edge = 99;   // distance to the nearest empty pixel or border
                for (int dy = -4; dy <= 4; dy++)
                    for (int dx = -4; dx <= 4; dx++)
                    {
                        int px = x + dx, py = y + dy;
                        if (px < 0 || py < 0 || px >= n || py >= n || src[py * n + px].a < 0.5f)
                            edge = Mathf.Min(edge, Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy)));
                    }
                if (edge <= 2) dst[y * n + x] = new Color(0.05f, 0.02f, 0.08f);
                else if (edge <= 4) dst[y * n + x] = new Color(1f, 0.98f, 0.75f);
            }
        tex.SetPixels(dst);
    }

    public static Sprite Make(string key, Func<float, float, Color> paint)
    {
        if (cache.TryGetValue(key, out var s) && s != null) return s;
        var tex = new Texture2D(64, 64);
        tex.wrapMode = TextureWrapMode.Clamp;
        for (int x = 0; x < 64; x++)
            for (int y = 0; y < 64; y++)
                tex.SetPixel(x, y, paint((x + 0.5f) / 64f, (y + 0.5f) / 64f));
        if (key != "vignette") Outline(tex);
        tex.Apply();
        s = Sprite.Create(tex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f), 64f);
        cache[key] = s;
        return s;
    }
}