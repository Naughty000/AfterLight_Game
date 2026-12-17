using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// ============ Existing 4 classes ============

public class UIButtonAnim : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    bool hover, pressed;

    void OnEnable() { hover = pressed = false; transform.localScale = Vector3.one; }

    public void OnPointerEnter(PointerEventData e) { hover = true; }
    public void OnPointerExit(PointerEventData e) { hover = false; pressed = false; }
    public void OnPointerDown(PointerEventData e) { pressed = true; }
    public void OnPointerUp(PointerEventData e) { pressed = false; }

    void Update()
    {
        float target = pressed ? 0.92f : hover ? 1.06f : 1f;
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * target, 15f * Time.unscaledDeltaTime);
    }
}

public class UIPanelAnim : MonoBehaviour
{
    CanvasGroup group;
    float t;

    void OnEnable()
    {
        if (group == null) group = gameObject.AddComponent<CanvasGroup>();
        t = 0f;
        Apply();
    }

    void Update()
    {
        if (t >= 1f) return;
        t = Mathf.Min(1f, t + Time.unscaledDeltaTime / 0.3f);
        Apply();
    }

    void Apply()
    {
        float ease = 1f - (1f - t) * (1f - t);
        group.alpha = ease;
        transform.localScale = Vector3.one * Mathf.Lerp(1.08f, 1f, ease);
    }
}

public class UIPulse : MonoBehaviour
{
    void Update()
    {
        transform.localScale = Vector3.one * (1f + Mathf.Sin(Time.unscaledTime * 2f) * 0.04f);
    }
}

public class UITextPop : MonoBehaviour
{
    Text text;
    string last = "";
    float t = 1f;

    void Awake() { text = GetComponent<Text>(); }

    void LateUpdate()
    {
        if (text.text != last) { last = text.text; t = 0f; }
        t = Mathf.Min(1f, t + Time.unscaledDeltaTime / 0.25f);
        transform.localScale = Vector3.one * Mathf.Lerp(1.6f, 1f, t);
    }
}

// ============ New 3 classes for the menu ============

// Gentle Y-bob (float) — used on secondary buttons
public class UIFloat : MonoBehaviour
{
    public float amplitude = 6f;
    public float speed = 2f;
    public float phase = 0f;

    RectTransform rt;
    Vector2 basePos;

    void Awake() { rt = GetComponent<RectTransform>(); basePos = rt.anchoredPosition; }

    void Update()
    {
        if (rt == null) return;
        rt.anchoredPosition = basePos + new Vector2(0f, Mathf.Sin(Time.unscaledTime * speed + phase) * amplitude);
    }
}

// Subtle pulse scale (title, PLAY button)
public class UIPulseScale : MonoBehaviour
{
    public float baseScale = 1f;
    public float amplitude = 0.04f;
    public float speed = 2.5f;

    void Update()
    {
        float s = baseScale + Mathf.Sin(Time.unscaledTime * speed) * amplitude;
        transform.localScale = Vector3.one * s;
    }
}

// Pulsing alpha glow (title backdrop, PLAY glow)
public class UIGlowPulse : MonoBehaviour
{
    Image img;
    Color baseColor;
    public float minAlpha = 0.15f;
    public float maxAlpha = 0.45f;
    public float speed = 2f;

    void Awake()
    {
        img = GetComponent<Image>();
        baseColor = img.color;
    }

    void Update()
    {
        if (img == null) return;
        float a = Mathf.Lerp(minAlpha, maxAlpha, 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * speed));
        img.color = new Color(baseColor.r, baseColor.g, baseColor.b, a);
    }
}