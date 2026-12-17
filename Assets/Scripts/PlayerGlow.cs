using UnityEngine;

public class PlayerGlow : MonoBehaviour
{
    public float glowRadius = 2.8f;
    public Color glowColor = new Color(0.2f, 0.95f, 1f, 0.55f);

    Transform player;
    SpriteRenderer glowSr;
    float pulseT;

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

    void Start()
    {
        var p = PlayerController.Instance;
        if (p == null) { enabled = false; return; }
        player = p.transform;

        var go = new GameObject("PlayerGlow");
        go.transform.SetParent(player, false);
        go.transform.localPosition = Vector3.zero;
        go.transform.localScale = Vector3.one * glowRadius;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = SoftGlowSprite();
        sr.color = glowColor;
        sr.sortingOrder = 2;
        glowSr = sr;
    }

    void Update()
    {
        if (glowSr == null) return;
        pulseT += Time.deltaTime * 2.5f;
        float pulse = 0.85f + 0.15f * Mathf.Sin(pulseT);
        Color c = glowColor;
        c.a = glowColor.a * pulse;
        glowSr.color = c;
    }
}