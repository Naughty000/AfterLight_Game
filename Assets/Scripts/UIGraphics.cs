using UnityEngine;

// Runtime-generated UI sprites: rounded rect, soft radial glow, vertical gradient.
// Avoids imported assets while giving buttons/cards real depth and shape.
public static class UIGraphics
{
    static Sprite roundedRect;
    static Sprite roundedRectThin;
    static Sprite softGlow;
    static Sprite verticalGrad;

    // ---------- Rounded rectangle ----------
    public static Sprite RoundedRect => roundedRect != null ? roundedRect : (roundedRect = MakeRoundedRect(128, 20, 3f, 1f));

    // Rounded rectangle with thin brighter border baked in (for card frames)
    public static Sprite RoundedRectThin => roundedRectThin != null ? roundedRectThin : (roundedRectThin = MakeRoundedRect(128, 20, 3f, 1f, true));

    // ---------- Soft radial glow ----------
    public static Sprite SoftGlow => softGlow != null ? softGlow : (softGlow = MakeSoftGlow(128));

    // ---------- Vertical gradient (white top → transparent-ish bottom) ----------
    public static Sprite VerticalGrad => verticalGrad != null ? verticalGrad : (verticalGrad = MakeVerticalGrad(64));

    static Sprite MakeRoundedRect(int size, int radius, float borderFrac, float cornerAlpha, bool withBorder = false)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        float halfSize = size * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float px = x + 0.5f - halfSize;
                float py = y + 0.5f - halfSize;
                float dx = Mathf.Abs(px) - (halfSize - radius);
                float dy = Mathf.Abs(py) - (halfSize - radius);
                float outsideDist = Mathf.Sqrt(Mathf.Max(dx, 0f) * Mathf.Max(dx, 0f) +
                                               Mathf.Max(dy, 0f) * Mathf.Max(dy, 0f));
                float insideDist = Mathf.Min(Mathf.Max(dx, dy), 0f);
                float signedDist = outsideDist + insideDist - radius;

                float alpha = Mathf.Clamp01(-signedDist);
                float a = Mathf.Pow(alpha, cornerAlpha);
                Color c = Color.white;

                if (withBorder && signedDist > -radius * 0.25f)
                    c = new Color(1f, 1f, 1f, 0.9f);

                c.a = a * (withBorder ? 1f : 1f);
                if (withBorder)
                {
                    // Border: draw lighter edge
                    bool onBorder = signedDist > -radius * 0.25f && signedDist < 0f;
                    if (onBorder) c = new Color(1f, 1f, 1f, 0.85f);
                    else c.a = a * 0.9f;
                }
                tex.SetPixel(x, y, c);
            }
        }
        tex.Apply();
        // 9-slice border of 20px so the corners stay rounded when stretched
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
                             SpriteMeshType.FullRect, new Vector4(20, 20, 20, 20));
    }

    static Sprite MakeSoftGlow(int size)
    {
        var tex = new Texture2D(size, size);
        tex.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = (x + 0.5f) / size;
                float v = (y + 0.5f) / size;
                float d = Mathf.Sqrt((u - 0.5f) * (u - 0.5f) + (v - 0.5f) * (v - 0.5f));
                float a = Mathf.Pow(Mathf.Clamp01(1f - d * 1.4f), 2.2f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
    }

    static Sprite MakeVerticalGrad(int size)
    {
        var tex = new Texture2D(1, size);
        for (int y = 0; y < size; y++)
        {
            float v = y / (float)(size - 1);
            tex.SetPixel(0, y, new Color(1f, 1f, 1f, v));
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, size), new Vector2(0.5f, 0.5f), 100f);
    }
}