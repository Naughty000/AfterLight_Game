using UnityEngine;

public class MoonController : MonoBehaviour
{
    Transform moon;
    SpriteRenderer moonSr;
    SpriteRenderer moonGlow;

    void Start()
    {
        var go = Art.CircleBox("Moon", new Vector2(-4f, -1f), new Vector2(1.5f, 1.5f), Color.white, -18);
        moon = go.transform;
        moon.SetParent(transform);
        moonSr = go.GetComponent<SpriteRenderer>();

        var glow = Art.CircleBox("MoonGlow", Vector2.zero, new Vector2(3.2f, 3.2f), new Color(1f, 1f, 0.9f, 0.15f), -19);
        glow.transform.SetParent(moon, false);
        glow.transform.localPosition = Vector3.zero;
        moonGlow = glow.GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (moon == null) return;
        float n = DayNightController.NightAmount;

        float moonX = Mathf.Lerp(-8f, -1f, n);
        float moonY = Mathf.Lerp(-4.5f, 4.2f, Mathf.SmoothStep(0f, 1f, n));
        moon.position = new Vector3(moonX, moonY, 0f);

        if (moonSr != null) moonSr.color = new Color(0.9f, 0.9f, 1f, Mathf.Lerp(0.2f, 1f, n));
        if (moonGlow != null) moonGlow.color = new Color(1f, 1f, 0.9f, Mathf.Lerp(0f, 0.18f, n));
    }
}