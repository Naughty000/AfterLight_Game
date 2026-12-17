using UnityEngine;

// Draws a running man over the player square. Starts by itself: no setup in the editor.
public class RunnerSkin : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        DontDestroyOnLoad(new GameObject("RunnerSkinManager", typeof(RunnerSkin)));
    }

    readonly Color skin = new Color(1f, 0.8f, 0.6f);
    readonly Color shirt = new Color(0.1f, 0.85f, 0.9f);
    readonly Color pants = new Color(0.85f, 0.85f, 0.95f);

    PlayerController player;
    SpriteRenderer body;
    Collider2D hitbox;
    Transform man;
    Transform[] thighs = new Transform[2], shins = new Transform[2];
    Transform[] arms = new Transform[2], forearms = new Transform[2];
    Sprite square, circle;
    float groundY, hurtUntil;
    int order;

    void OnEnable() { GameEvents.LifeLost += OnHurt; GameEvents.RunStarted += OnRun; }
    void OnDisable() { GameEvents.LifeLost -= OnHurt; GameEvents.RunStarted -= OnRun; }
    void OnHurt(int lives) { hurtUntil = Time.time + 1.5f; }
    void OnRun() { hurtUntil = 0f; }

    void LateUpdate()
    {
        if (player == null)
        {
            if (man != null) Destroy(man.gameObject);
            player = FindAnyObjectByType<PlayerController>();
            if (player == null) return;

            body = player.GetComponentInChildren<SpriteRenderer>();
            hitbox = player.GetComponentInChildren<Collider2D>();
            order = body != null ? body.sortingOrder + 1 : 10;
            groundY = player.transform.position.y;
            Build();
        }

        if (body != null) body.forceRenderingOff = true;   // hide the square

        var box = hitbox as BoxCollider2D;
        bool sliding = box != null && box.size.y < 0.6f;
        Vector3 pos = player.transform.position;
        // Sliding: lean back with legs forward instead of shrinking
        man.position = sliding ? pos + Vector3.down * 0.23f : pos;
        man.rotation = Quaternion.Euler(0, 0, sliding ? 70f : -8f);
        man.localScale = Vector3.one * 0.95f;
        // Blink after getting hurt
        man.gameObject.SetActive(player.gameObject.activeInHierarchy
                                 && (Time.time > hurtUntil || (int)(Time.time * 12f) % 2 == 0));

        float y = player.transform.position.y;
        groundY = Mathf.Min(groundY, y);
        bool jumping = y > groundY + 0.15f;
        float t = Time.time * 14f;

        for (int i = 0; i < 2; i++)
        {
            float swing = Mathf.Sin(t + i * Mathf.PI);
            float hip = jumping ? (i == 0 ? 65f : -35f) : swing * 45f;
            float knee = jumping ? -70f : -20f - Mathf.Max(0f, Mathf.Cos(t + i * Mathf.PI)) * 70f;
            thighs[i].localRotation = Quaternion.Euler(0, 0, hip);
            shins[i].localRotation = Quaternion.Euler(0, 0, knee);
            arms[i].localRotation = Quaternion.Euler(0, 0, jumping ? (i == 0 ? -60f : 120f) : -swing * 50f);
            forearms[i].localRotation = Quaternion.Euler(0, 0, 75f);
            if (sliding)
            {
                thighs[i].localRotation = Quaternion.Euler(0, 0, i == 0 ? 10f : 35f);
                shins[i].localRotation = Quaternion.Euler(0, 0, i == 0 ? 0f : -70f);
                arms[i].localRotation = Quaternion.Euler(0, 0, i == 0 ? -70f : -30f);
            }
        }
    }

    void Build()
    {
        if (square == null) { square = MakeSprite(false); circle = MakeSprite(true); }
        man = new GameObject("RunnerMan").transform;

        for (int i = 0; i < 2; i++)
        {
            float shade = i == 0 ? 1f : 0.65f;      // far side is darker
            int layer = i == 0 ? order + 2 : order;

            thighs[i] = Limb(man, new Vector2(0, -0.08f), 0.22f, 0.11f, pants * shade, layer);
            shins[i] = Limb(thighs[i], new Vector2(0, -0.21f), 0.21f, 0.09f, pants * shade, layer);
            arms[i] = Limb(man, new Vector2(0, 0.18f), 0.18f, 0.08f, shirt * shade, layer);
            forearms[i] = Limb(arms[i], new Vector2(0, -0.17f), 0.16f, 0.07f, skin * shade, layer);
            Part(shins[i], circle, new Vector2(0.04f, -0.21f), new Vector2(0.15f, 0.08f), new Color(0.9f, 0.2f, 0.2f) * shade, layer);   // shoe
            Part(forearms[i], circle, new Vector2(0, -0.17f), new Vector2(0.08f, 0.08f), skin * shade, layer);   // hand
        }

        Part(man, square, new Vector2(0, 0.07f), new Vector2(0.17f, 0.32f), shirt, order + 1);
        Part(man, circle, new Vector2(0, 0.22f), new Vector2(0.19f, 0.14f), shirt, order + 1);              // shoulders
        Part(man, circle, new Vector2(0, -0.08f), new Vector2(0.17f, 0.13f), pants, order + 1);             // hips
        Part(man, circle, new Vector2(-0.01f, 0.41f), new Vector2(0.27f, 0.24f), new Color(0.25f, 0.13f, 0.07f), order + 1);  // hair
        Part(man, circle, new Vector2(0.03f, 0.36f), new Vector2(0.23f, 0.23f), skin, order + 2);           // face
        Part(man, circle, new Vector2(0.09f, 0.38f), new Vector2(0.04f, 0.04f), Color.black, order + 3);    // eye
    }

    Transform Limb(Transform parent, Vector2 joint, float length, float width, Color color, int layer)
    {
        Transform pivot = new GameObject("Limb").transform;
        pivot.SetParent(parent, false);
        pivot.localPosition = joint;
        Part(pivot, square, new Vector2(0, -length / 2f), new Vector2(width, length), color, layer);
        return pivot;
    }

    void Part(Transform parent, Sprite sprite, Vector2 pos, Vector2 size, Color color, int layer)
    {
        var go = new GameObject("Part", typeof(SpriteRenderer));
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = new Vector3(size.x, size.y, 1f);

        var sr = go.GetComponent<SpriteRenderer>();
        sr.sprite = sprite;
        color.a = 1f;
        sr.color = color;
        sr.sortingOrder = layer;
        if (body != null) sr.sortingLayerID = body.sortingLayerID;
    }

    static Sprite MakeSprite(bool round)
    {
        const int n = 32;
        var tex = new Texture2D(n, n);
        for (int x = 0; x < n; x++)
            for (int y = 0; y < n; y++)
            {
                bool inside = !round || Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(16, 16)) <= 16;
                tex.SetPixel(x, y, inside ? Color.white : Color.clear);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
    }
}