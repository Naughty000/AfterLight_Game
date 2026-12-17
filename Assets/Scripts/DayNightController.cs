using UnityEngine;

public class DayNightController : MonoBehaviour
{
    public static float NightAmount { get; private set; }

    public Color dayColor = new Color(0.28f, 0.42f, 0.78f);
    public Color sunsetColor = new Color(0.85f, 0.38f, 0.35f);
    public Color nightColor = new Color(0.03f, 0.04f, 0.12f);

    public float metersToFullNight = 600f;

    Camera cam;
    Transform sun;
    SpriteRenderer sunSr;
    SpriteRenderer sunGlow;

    void Start()
    {
        cam = Camera.main;
        CreateSun();
    }

    void CreateSun()
    {
        var go = Art.CircleBox("Sun", new Vector2(5f, 3f), new Vector2(1.4f, 1.4f), new Color(1f, 0.9f, 0.55f), -19);
        sun = go.transform;
        sun.SetParent(transform);
        sunSr = go.GetComponent<SpriteRenderer>();

        var glow = Art.CircleBox("SunGlow", Vector2.zero, new Vector2(3.5f, 3.5f), new Color(1f, 0.7f, 0.4f, 0.28f), -20);
        glow.transform.SetParent(sun, false);
        glow.transform.localPosition = Vector3.zero;
        sunGlow = glow.GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (ScoreManager.Instance == null) return;

        float dist = (GameManager.Instance.State == GameState.MainMenu) ? 0f : ScoreManager.Instance.Distance;
        NightAmount = Mathf.Clamp01(dist / metersToFullNight);

        // Don't overwrite sky if SkyGradient is active
        if (cam != null && SkyGradient.Instance == null)
        {
            if (NightAmount < 0.5f)
                cam.backgroundColor = Color.Lerp(dayColor, sunsetColor, NightAmount * 2f);
            else
                cam.backgroundColor = Color.Lerp(sunsetColor, nightColor, (NightAmount - 0.5f) * 2f);
        }

        if (sun != null)
        {
            float sunX = Mathf.Lerp(5f, 8.5f, NightAmount);
            float sunY = Mathf.Lerp(3.2f, -2.4f, NightAmount * NightAmount);
            sun.position = new Vector3(sunX, sunY, 0f);

            if (sunSr != null)
                sunSr.color = Color.Lerp(new Color(1f, 0.9f, 0.55f, 1f), new Color(1f, 0.35f, 0.2f, 0.55f), NightAmount);
            if (sunGlow != null)
                sunGlow.color = new Color(1f, 0.7f, 0.4f, 0.28f * (1f - NightAmount * 0.6f));
        }
    }
}