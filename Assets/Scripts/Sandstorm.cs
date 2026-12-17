using UnityEngine;
using UnityEngine.UI;

// DESERT TWIST — sandstorms.
// Every few seconds a dust cloud rolls in, dims the world, and hides obstacles.
// Activates only when the current biome is Desert.
public class Sandstorm : MonoBehaviour
{
    public float cycleInterval = 22f;    // seconds between storms
    public float stormDuration = 5f;     // seconds each storm lasts
    public float minAlpha = 0.45f;       // peak darkness
    public Color stormColor = new Color(0.85f, 0.65f, 0.35f, 1f);

    Image overlay;
    Canvas overlayCanvas;
    float timer;
    bool inStorm;

    void Awake() { BuildOverlay(); }

    void OnEnable() { GameEvents.RunStarted += OnRunReset; }
    void OnDisable() { GameEvents.RunStarted -= OnRunReset; }
    void OnRunReset() { timer = cycleInterval; inStorm = false; }

    void BuildOverlay()
    {
        var canvasGO = new GameObject("SandstormCanvas", typeof(Canvas), typeof(CanvasScaler));
        canvasGO.transform.SetParent(transform, false);
        var c = canvasGO.GetComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = 10;
        var s = canvasGO.GetComponent<CanvasScaler>();
        s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        s.referenceResolution = new Vector2(1280, 720);
        s.matchWidthOrHeight = 0.5f;
        overlayCanvas = c;

        var imgGO = new GameObject("SandstormOverlay", typeof(RectTransform), typeof(Image));
        imgGO.transform.SetParent(canvasGO.transform, false);
        var r = imgGO.GetComponent<RectTransform>();
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
        r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
        overlay = imgGO.GetComponent<Image>();
        overlay.color = new Color(stormColor.r, stormColor.g, stormColor.b, 0f);
        overlay.raycastTarget = false;
    }

    void Update()
    {
        bool playing = GameManager.Instance != null && GameManager.Instance.IsPlaying;
        bool isDesert = BiomeManager.Instance != null
                        && BiomeManager.Instance.Current != null
                        && BiomeManager.Instance.Current.shape == BiomeShape.Desert;

        if (!playing || !isDesert)
        {
            if (overlay != null)
            {
                Color cur = overlay.color;
                cur.a = Mathf.MoveTowards(cur.a, 0f, Time.deltaTime * 2f);
                overlay.color = cur;
            }
            return;
        }

        timer -= Time.deltaTime;

        if (!inStorm && timer <= cycleInterval - stormDuration)
            inStorm = true;

        if (inStorm && timer <= 0f)
        {
            timer = cycleInterval;
            inStorm = false;
        }

        // Ramp alpha up at start of storm, hold, ramp down at end
        float targetAlpha = 0f;
        if (inStorm)
        {
            float stormProgress = (cycleInterval - stormDuration) - timer;   // 0 → stormDuration
            if (stormProgress < 1f)
                targetAlpha = Mathf.Lerp(0f, minAlpha, stormProgress);       // fade in 1s
            else if (stormProgress > stormDuration - 1f)
                targetAlpha = Mathf.Lerp(minAlpha, 0f, (stormProgress - (stormDuration - 1f)));   // fade out 1s
            else
                targetAlpha = minAlpha;                                       // hold
        }

        if (overlay != null)
        {
            Color cur = overlay.color;
            cur.a = Mathf.MoveTowards(cur.a, targetAlpha, Time.deltaTime * 3f);
            overlay.color = cur;
        }
    }
}