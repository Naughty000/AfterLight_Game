using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// IMPROVEMENT 5: Sunrise ending.
// When Level 5 is won, plays a sunrise transition:
// - sky fills with warm golden light
// - dark→bright wash over the world
// - special "SUNRISE" title card
// - sets StoryComplete = true in PlayerPrefs
public class SunriseEnding : MonoBehaviour
{
    public static SunriseEnding Instance { get; private set; }

    Image washOverlay;       // full-screen overlay for the sunrise fade
    Text endingTitle;
    Text endingSubtitle;
    Text endingCredits;
    Canvas endingCanvas;
    GameObject endingRoot;

    void Awake()
    {
        Instance = this;
        BuildEndingCanvas();
    }

    void OnEnable() { GameEvents.RunWon += OnRunWon; }
    void OnDisable() { GameEvents.RunWon -= OnRunWon; }

    void BuildEndingCanvas()
    {
        var canvasGO = new GameObject("SunriseEndingCanvas", typeof(Canvas), typeof(CanvasScaler));
        canvasGO.transform.SetParent(transform, false);
        var c = canvasGO.GetComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = 60;
        var s = canvasGO.GetComponent<CanvasScaler>();
        s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        s.referenceResolution = new Vector2(1280, 720);
        s.matchWidthOrHeight = 0.5f;
        endingCanvas = c;

        // Root panel — hidden until triggered
        endingRoot = new GameObject("EndingRoot", typeof(RectTransform));
        endingRoot.transform.SetParent(canvasGO.transform, false);
        var r = endingRoot.GetComponent<RectTransform>();
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
        r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
        endingRoot.SetActive(false);

        // Warm golden overlay that fades in
        var washGO = new GameObject("SunriseWash", typeof(RectTransform), typeof(Image));
        washGO.transform.SetParent(endingRoot.transform, false);
        var wr = washGO.GetComponent<RectTransform>();
        wr.anchorMin = Vector2.zero; wr.anchorMax = Vector2.one;
        wr.offsetMin = Vector2.zero; wr.offsetMax = Vector2.zero;
        washOverlay = washGO.GetComponent<Image>();
        washOverlay.color = new Color(1f, 0.65f, 0.25f, 0f);   // starts transparent
        washOverlay.raycastTarget = false;

        // Title
        endingTitle = MakeText(endingRoot.transform, "SUNRISE", 110,
                               new Vector2(0, 80), new Vector2(1200, 140), new Color(1f, 0.95f, 0.75f, 0f));
        endingTitle.fontStyle = FontStyle.Bold;

        // Subtitle
        endingSubtitle = MakeText(endingRoot.transform, "The night is over. The city is safe.", 32,
                                  new Vector2(0, -40), new Vector2(1200, 60), new Color(1f, 0.9f, 0.85f, 0f));

        // Credits
        endingCredits = MakeText(endingRoot.transform, "AFTERLIGHT\n\na neon survival run", 22,
                                 new Vector2(0, -200), new Vector2(1200, 100), new Color(0.85f, 0.9f, 1f, 0f));
    }

    Text MakeText(Transform parent, string txt, int fontSize, Vector2 pos, Vector2 size, Color color)
    {
        var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0.5f, 0.5f);
        r.anchorMax = new Vector2(0.5f, 0.5f);
        r.pivot = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = pos;
        r.sizeDelta = size;
        var t = go.GetComponent<Text>();
        t.font = Font.CreateDynamicFontFromOSFont("Arial", 28);
        t.fontSize = fontSize;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = color;
        t.text = txt;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }

    void OnRunWon()
    {
        // Only trigger on Level 5
        if (LevelManager.Instance == null) return;
        if (LevelManager.Instance.CurrentLevelIndex != 5) return;

        // Mark story complete
        PlayerPrefs.SetInt("StoryComplete", 1);
        PlayerPrefs.Save();

        // Play sunrise ending
        StartCoroutine(PlaySunrise());
    }

    IEnumerator PlaySunrise()
    {
        endingRoot.SetActive(true);

        // Fade in warm wash + text over 2.5 seconds
        float dur = 2.5f;
        float t = 0f;
        Color washStart = new Color(1f, 0.65f, 0.25f, 0f);
        Color washEnd = new Color(1f, 0.65f, 0.25f, 0.85f);

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / dur;
            float e = 1f - (1f - t) * (1f - t);

            washOverlay.color = Color.Lerp(washStart, washEnd, e);
            var tc = endingTitle.color; tc.a = e; endingTitle.color = tc;
            var sc = endingSubtitle.color; sc.a = e; endingSubtitle.color = sc;
            var cc = endingCredits.color; cc.a = e; endingCredits.color = cc;

            yield return null;
        }

        // Hold 4 seconds
        yield return new WaitForSecondsRealtime(4f);

        // Fade out to let the normal Win screen appear
        t = 0f;
        Color washEndOut = new Color(1f, 0.65f, 0.25f, 0.85f);
        Color washStartOut = new Color(1f, 0.65f, 0.25f, 0f);
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / 1.2f;
            washOverlay.color = Color.Lerp(washEndOut, washStartOut, t);
            var tc = endingTitle.color; tc.a = 1f - t; endingTitle.color = tc;
            var sc = endingSubtitle.color; sc.a = 1f - t; endingSubtitle.color = sc;
            var cc = endingCredits.color; cc.a = 1f - t; endingCredits.color = cc;
            yield return null;
        }

        endingRoot.SetActive(false);
    }
}