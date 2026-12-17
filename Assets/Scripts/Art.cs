using System.Collections.Generic;
using UnityEngine;

public static class Art
{
    static Sprite square;
    static Sprite circle;
    static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    public static Sprite Square
    {
        get
        {
            if (square == null)
            {
                var tex = new Texture2D(1, 1);
                tex.SetPixel(0, 0, Color.white);
                tex.Apply();
                square = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
            }
            return square;
        }
    }

    public static Sprite Circle
    {
        get
        {
            if (circle == null)
            {
                // Generate a smooth 64x64 circle
                int size = 64;
                var tex = new Texture2D(size, size);
                float radius = size / 2f;
                Vector2 center = new Vector2(radius, radius);

                for (int x = 0; x < size; x++)
                {
                    for (int y = 0; y < size; y++)
                    {
                        float dist = Vector2.Distance(new Vector2(x, y), center);
                        // If it's inside the circle, color it white. Otherwise, make it transparent.
                        tex.SetPixel(x, y, dist <= radius ? Color.white : Color.clear);
                    }
                }
                tex.Apply();
                circle = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            }
            return circle;
        }
    }

    public static Sprite Get(string name)
    {
        if (string.IsNullOrEmpty(name)) return Square;
        if (cache.TryGetValue(name, out var s) && s != null) return s;

        s = Resources.Load<Sprite>("Sprites/" + name);
        if (s == null) s = Square;
        cache[name] = s;
        return s;
    }

    public static GameObject Box(string name, Vector2 pos, Vector2 size, Color color, int order)
    {
        var go = new GameObject(name);
        go.transform.position = pos;
        go.transform.localScale = new Vector3(size.x, size.y, 1f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Square;
        sr.color = color;
        sr.sortingOrder = order;
        return go;
    }

    public static GameObject SpriteBox(string name, Vector2 pos, Vector2 size, Color tint, int order, string spriteName)
    {
        var go = new GameObject(name);
        go.transform.position = pos;
        var sp = Get(spriteName);
        float ppu = sp.pixelsPerUnit;
        go.transform.localScale = new Vector3(size.x * ppu / sp.rect.width, size.y * ppu / sp.rect.height, 1f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sp;
        sr.color = tint;
        sr.sortingOrder = order;
        return go;
    }

    // NEW: Helper to draw a perfect circle
    public static GameObject CircleBox(string name, Vector2 pos, Vector2 size, Color color, int order)
    {
        var go = new GameObject(name);
        go.transform.position = pos;
        go.transform.localScale = new Vector3(size.x, size.y, 1f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Circle;
        sr.color = color;
        sr.sortingOrder = order;
        return go;
    }
}