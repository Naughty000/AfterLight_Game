using UnityEngine;

public class ObstacleGlow : MonoBehaviour
{
    SpriteRenderer glowSr;
    Color baseColor;
    float pulsePhase;
    static Sprite softGlow;

    static Sprite SoftGlowSprite()
    {
        if (softGlow != null) return softGlow;
        const int n = 96;
        var tex = new Texture2D(n, n);
        for (int x = 0; x < n; x++)
        {
            for (int y = 0; y < n; y++)
            {
                float dx = (x + 0.5f) / n * 2f - 1f;
                float dy = (y + 0.5f) / n * 2f - 1f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Pow(Mathf.Clamp01(1f - d), 2.2f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        softGlow = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
        return softGlow;
    }

    public void Setup(Color color, float radius = 2.0f)
    {
        baseColor = color;
        pulsePhase = Random.value * 6.28f;

        var go = new GameObject("ObstacleGlow");
        go.transform.SetParent(transform, false);
        go.transform.localPosition = Vector3.zero;
        go.transform.localScale = Vector3.one * radius;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = SoftGlowSprite();
        sr.color = color;
        sr.sortingOrder = 1;
        glowSr = sr;
    }

    void Update()
    {
        if (glowSr == null) return;
        float pulse = 0.8f + 0.2f * Mathf.Sin(Time.time * 4f + pulsePhase);
        glowSr.color = new Color(baseColor.r, baseColor.g, baseColor.b, baseColor.a * pulse);
    }
}