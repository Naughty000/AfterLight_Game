using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Sensation layer: progress bar, pop-ups, rising coin notes, fever streak, hit freeze,
// screen flash, final stretch and a star celebration. Starts by itself.
public class GameJuice : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init() { new GameObject("GameJuice", typeof(GameJuice)); }

    class Bit { public RectTransform r; public Graphic g; public Vector2 v; public float life, max, gravity, spin; }

    readonly List<Bit> bits = new List<Bit>();
    Transform root;
    Font font;
    Image flash, barBack, barFill, fever;
    Text barText, banner;
    AudioSource audioSource;
    AudioClip note;
    int streak, hits;
    float bannerTime;
    bool finalShown;

    void Start()
    {
        font = Font.CreateDynamicFontFromOSFont("Arial", 40);
        var canvas = new GameObject("JuiceCanvas", typeof(Canvas), typeof(CanvasScaler));
        var c = canvas.GetComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = 70;
        var s = canvas.GetComponent<CanvasScaler>();
        s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        s.referenceResolution = new Vector2(1280, 720);
        s.matchWidthOrHeight = 0.5f;
        root = canvas.transform;

        fever = Box(new Vector2(0.5f, 0f), new Vector2(0, 5), new Vector2(3000, 14), Color.clear);
        flash = Box(new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(3000, 2000), Color.clear);
        barBack = Box(new Vector2(0.5f, 1f), new Vector2(0, -28), new Vector2(428, 26), new Color(0, 0, 0, 0.65f));
        barFill = Box(new Vector2(0f, 0.5f), new Vector2(4, 0), new Vector2(0, 18), Color.cyan);
        barFill.transform.SetParent(barBack.transform, false);
        barFill.rectTransform.pivot = new Vector2(0f, 0.5f);
        barText = Label("", 18, new Vector2(0.5f, 1f), new Vector2(0, -28));
        banner = Label("", 64, new Vector2(0.5f, 0.5f), new Vector2(0, 190));

        audioSource = gameObject.AddComponent<AudioSource>();
        var data = new float[5300];
        for (int i = 0; i < data.Length; i++)
            data[i] = Mathf.Sin(2f * Mathf.PI * 660f * i / 44100f) * (1f - (float)i / data.Length) * 0.35f;
        note = AudioClip.Create("note", data.Length, 1, 44100, false);
        note.SetData(data, 0);
    }

    void OnEnable()
    {
        GameEvents.RunStarted += OnRun;
        GameEvents.EnergyCollected += OnCoin;
        GameEvents.NearMiss += OnNearMiss;
        GameEvents.LifeLost += OnHit;
        GameEvents.StateChanged += OnState;
    }
    void OnDisable()
    {
        GameEvents.RunStarted -= OnRun;
        GameEvents.EnergyCollected -= OnCoin;
        GameEvents.NearMiss -= OnNearMiss;
        GameEvents.LifeLost -= OnHit;
        GameEvents.StateChanged -= OnState;
    }

    void OnRun()
    {
        streak = hits = 0;
        finalShown = false;
        bannerTime = 0f;
        foreach (var b in bits) Destroy(b.r.gameObject);
        bits.Clear();
    }

    void OnCoin()
    {
        streak++;
        if (!Options.Muted)
        {
            audioSource.pitch = 1f + Mathf.Min(streak, 16) * 0.06f;   // each coin sounds higher
            audioSource.PlayOneShot(note, Options.MasterVolume);
        }
        PopUp("+1", Color.yellow, 34);
        Burst(PlayerScreen(), 6, 180f);
        if (streak == 10) Banner("FEVER!");
    }

    void OnNearMiss() { PopUp("WOW! +5", Color.cyan, 40); Burst(PlayerScreen(), 14, 320f); }

    void OnHit(int lives)
    {
        hits++;
        streak = 0;
        flash.color = new Color(1f, 0.1f, 0.1f, Options.ReducedShake ? 0.25f : 0.55f);
        PopUp("OUCH!", new Color(1f, 0.35f, 0.3f), 48);
        if (!Options.ReducedShake) StartCoroutine(HitStop());
    }

    IEnumerator HitStop()
    {
        Time.timeScale = 0.05f;
        yield return new WaitForSecondsRealtime(0.12f);
        if (GameManager.Instance.IsPlaying) Time.timeScale = 1f;
    }

    void OnState(GameState state)
    {
        if (state == GameState.MainMenu) OnRun();
        if (state != GameState.Won) return;

        int stars = Mathf.Clamp(3 - hits, 1, 3);
        Banner(new string('★', stars) + new string('☆', 3 - stars));
        bannerTime = 4f;
        for (int i = 0; i < 6; i++)
            Burst(new Vector2(Screen.width * (0.1f + 0.16f * i), Screen.height * 0.75f), 18, 420f);
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        var gm = GameManager.Instance;
        var diff = DifficultyManager.Instance;
        var score = ScoreManager.Instance;
        bool playing = gm != null && gm.IsPlaying && diff != null && score != null;

        barBack.gameObject.SetActive(playing);
        barText.gameObject.SetActive(playing);
        if (playing)
        {
            float now = diff.CurrentGoalType == GoalType.Distance ? score.Distance
                      : diff.CurrentGoalType == GoalType.Energy ? score.Energy : diff.Elapsed;
            float p = Mathf.Clamp01(now / Mathf.Max(1f, diff.TargetGoalAmount));
            barFill.rectTransform.sizeDelta = new Vector2(420f * p, 18);
            barFill.color = p < 0.8f ? Color.Lerp(Color.cyan, Color.green, p)
                                     : Color.Lerp(Color.yellow, Color.red, Mathf.PingPong(Time.time * 4f, 1f));
            barText.text = "GOAL " + Mathf.FloorToInt(p * 100f) + "%";
            if (p >= 0.8f && !finalShown) { finalShown = true; Banner("FINAL STRETCH!"); }

            if (streak >= 10 && Random.value < 0.4f) Burst(PlayerScreen(), 1, 160f);
        }

        fever.color = playing && streak >= 10 ? Color.HSVToRGB(Mathf.Repeat(Time.time, 1f), 0.9f, 1f) : Color.clear;
        flash.color = Color.Lerp(flash.color, Color.clear, dt * 7f);

        bannerTime -= dt;
        banner.enabled = bannerTime > 0f;
        banner.transform.localScale = Vector3.one * (1f + 0.08f * Mathf.Sin(Time.unscaledTime * 10f));

        for (int i = bits.Count - 1; i >= 0; i--)
        {
            var b = bits[i];
            b.life -= dt;
            if (b.life <= 0f) { Destroy(b.r.gameObject); bits.RemoveAt(i); continue; }
            b.v.y -= b.gravity * dt;
            b.r.position += (Vector3)(b.v * dt);
            b.r.Rotate(0, 0, b.spin * dt);
            Color col = b.g.color; col.a = Mathf.Clamp01(b.life / b.max * 2f); b.g.color = col;
        }
    }

    void Banner(string text) { banner.text = text; banner.color = new Color(1f, 0.9f, 0.3f); bannerTime = 1.6f; }

    Vector2 PlayerScreen()
    {
        if (PlayerController.Instance == null || Camera.main == null) return new Vector2(Screen.width * 0.25f, Screen.height * 0.3f);
        return Camera.main.WorldToScreenPoint(PlayerController.Instance.transform.position + Vector3.up * 0.6f);
    }

    void PopUp(string text, Color color, int size)
    {
        var t = Label(text, size, Vector2.zero, Vector2.zero);
        t.color = color;
        t.rectTransform.position = PlayerScreen() + new Vector2(Random.Range(-20f, 20f), 30f);
        bits.Add(new Bit { r = t.rectTransform, g = t, v = new Vector2(0, 110f), life = 0.8f, max = 0.8f });
    }

    void Burst(Vector2 at, int count, float speed)
    {
        for (int i = 0; i < count; i++)
        {
            var img = Box(Vector2.zero, Vector2.zero, new Vector2(10, 10), Color.HSVToRGB(Random.value, 0.7f, 1f));
            img.rectTransform.position = at;
            bits.Add(new Bit { r = img.rectTransform, g = img, v = Random.insideUnitCircle * speed, life = 0.9f, max = 0.9f, gravity = 500f, spin = 400f });
        }
    }

    Image Box(Vector2 anchor, Vector2 pos, Vector2 size, Color color)
    {
        var img = new GameObject("Box", typeof(Image)).GetComponent<Image>();
        img.transform.SetParent(root, false);
        var r = img.rectTransform;
        r.anchorMin = r.anchorMax = anchor;
        r.anchoredPosition = pos;
        r.sizeDelta = size;
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    Text Label(string text, int size, Vector2 anchor, Vector2 pos)
    {
        var t = new GameObject("Text", typeof(Text), typeof(Outline)).GetComponent<Text>();
        t.transform.SetParent(root, false);
        var r = t.rectTransform;
        r.anchorMin = r.anchorMax = anchor;
        r.anchoredPosition = pos;
        r.sizeDelta = new Vector2(900, 90);
        t.font = font; t.fontSize = size; t.fontStyle = FontStyle.Bold; t.text = text;
        t.alignment = TextAnchor.MiddleCenter;
        t.raycastTarget = false;
        return t;
    }
}