using UnityEngine;
using UnityEngine.UI;

// One gameplay twist per biome: Ice = slippery, Desert = sandstorms, Volcano = lava geysers.
// City and Jungle stay unchanged so players can learn the basics first. Starts by itself.
[DefaultExecutionOrder(100)]   // runs after PlayerController, so it can soften its movement
public class LevelTwists : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init() { new GameObject("LevelTwists", typeof(LevelTwists)); }

    Image storm;
    Text message;
    float clock, slideSpeed, messageTime;
    Transform geyser;
    SpriteRenderer geyserSr;
    bool geyserHit;

    void Start()
    {
        var canvas = new GameObject("TwistCanvas", typeof(Canvas));
        var c = canvas.GetComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = 45;   // above the scenery, below the HUD

        // Sand is thickest on the right, where hurdles come from
        var tex = new Texture2D(64, 1) { wrapMode = TextureWrapMode.Clamp };
        for (int x = 0; x < 64; x++) tex.SetPixel(x, 0, new Color(0.85f, 0.62f, 0.3f, Mathf.Clamp01(x / 30f)));
        tex.Apply();

        storm = new GameObject("Storm", typeof(Image)).GetComponent<Image>();
        storm.transform.SetParent(canvas.transform, false);
        storm.sprite = Sprite.Create(tex, new Rect(0, 0, 64, 1), new Vector2(0.5f, 0.5f));
        var r = storm.rectTransform;
        r.anchorMin = new Vector2(0.4f, 0f); r.anchorMax = Vector2.one;
        r.offsetMin = r.offsetMax = Vector2.zero;
        storm.raycastTarget = false;
        storm.color = Color.clear;

        message = new GameObject("Message", typeof(Text), typeof(Outline)).GetComponent<Text>();
        message.transform.SetParent(canvas.transform, false);
        message.font = Font.CreateDynamicFontFromOSFont("Arial", 36);
        message.fontSize = 36;
        message.alignment = TextAnchor.MiddleCenter;
        message.rectTransform.sizeDelta = new Vector2(900, 60);
        message.rectTransform.anchoredPosition = new Vector2(0, 60);
        message.raycastTarget = false;
    }

    void OnEnable() { GameEvents.RunStarted += ResetRun; }
    void OnDisable() { GameEvents.RunStarted -= ResetRun; }

    void ResetRun()
    {
        clock = slideSpeed = 0f;
        if (geyser != null) Destroy(geyser.gameObject);
        var biome = Current();
        Say(biome == BiomeShape.Ice ? "Slippery ice!" :
            biome == BiomeShape.Desert ? "Watch for sandstorms!" :
            biome == BiomeShape.Volcano ? "Jump over the lava!" : "");
    }

    static BiomeShape Current()
    {
        var b = BiomeManager.Instance;
        return b != null && b.Current != null ? b.Current.shape : BiomeShape.City;
    }

    void Say(string text) { message.text = text; messageTime = 2.5f; }

    bool Playing => GameManager.Instance != null && GameManager.Instance.IsPlaying;

    // ICE: speed changes slowly, so the runner slides
    void FixedUpdate()
    {
        var player = PlayerController.Instance;
        if (!Playing || player == null || Current() != BiomeShape.Ice) return;
        var rb = player.GetComponent<Rigidbody2D>();
        var v = rb.linearVelocity;
        slideSpeed = Mathf.MoveTowards(slideSpeed, v.x, 9f * Time.fixedDeltaTime);
        v.x = slideSpeed;
        rb.linearVelocity = v;
    }

    void Update()
    {
        bool playing = Playing;
        message.enabled = playing && messageTime > 0f;
        if (!playing)
        {
            storm.color = Color.clear;
            var state = GameManager.Instance != null ? GameManager.Instance.State : GameState.MainMenu;
            if (state != GameState.Paused && geyser != null) Destroy(geyser.gameObject);
            return;
        }

        messageTime -= Time.deltaTime;
        clock += Time.deltaTime;
        var biome = Current();

        // DESERT: every 10 s, a warning and then 3.5 s of sand
        float alpha = 0f;
        if (biome == BiomeShape.Desert)
        {
            float t = clock % 10f;
            if (clock > 4f && t >= 4.5f && t - Time.deltaTime < 4.5f) Say("SANDSTORM!");
            if (clock > 4f && t > 6f && t < 9.5f) alpha = 0.8f;
        }
        storm.color = new Color(1f, 1f, 1f, Mathf.MoveTowards(storm.color.a, alpha, Time.deltaTime * 2f));

        if (biome == BiomeShape.Volcano) Geysers();
    }

    void Geysers()
    {
        float ground = SpawnFactory.Instance.groundTop;

        if (geyser == null)
        {
            if (clock < 7f) return;
            geyser = Art.Box("Geyser", new Vector2(12f, ground), new Vector2(1f, 0.15f), Color.red, 3).transform;
            geyserSr = geyser.GetComponent<SpriteRenderer>();
            geyserHit = false;
            clock = 0f;
        }

        Vector3 p = geyser.position;
        p.x -= DifficultyManager.Instance.GameSpeed * Time.deltaTime;

        // Never place a geyser on top of another hurdle: cancel it while it is still far away
        if (p.x > 6f)
            foreach (var o in FindObjectsByType<Obstacle>(FindObjectsSortMode.None))
                if (Mathf.Abs(o.transform.position.x - p.x) < 3.5f) { Destroy(geyser.gameObject); clock = 4f; return; }

        var player = PlayerController.Instance.transform.position;
        bool erupting = p.x - player.x < 3.5f;
        float height = erupting ? 0.9f + Mathf.Sin(Time.time * 30f) * 0.1f : 0.15f;
        p.y = ground + height / 2f;
        geyser.position = p;
        geyser.localScale = new Vector3(erupting ? 0.7f : 1.2f, height, 1f);
        geyserSr.color = Color.Lerp(Color.red, Color.yellow, Mathf.PingPong(Time.time * (erupting ? 10f : 4f), 1f));

        if (!geyserHit && erupting && Mathf.Abs(p.x - player.x) < 0.5f && player.y < ground + 1f)
        {
            geyserHit = true;
            PlayerHealth.Instance.TakeHit();
            if (AudioManager.Instance != null) AudioManager.Instance.PlayHit();
            if (CameraShake.Instance != null) CameraShake.Instance.Shake();
        }

        if (p.x < -14f) { Destroy(geyser.gameObject); clock = 3f; }
    }
}