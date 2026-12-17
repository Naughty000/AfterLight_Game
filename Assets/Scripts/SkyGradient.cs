using UnityEngine;

public class SkyGradient : MonoBehaviour
{
    public static SkyGradient Instance { get; private set; }

    public Color dayTop = new Color(0.30f, 0.42f, 0.78f);
    public Color dayBottom = new Color(0.70f, 0.85f, 1.00f);
    public Color sunsetTop = new Color(0.45f, 0.20f, 0.50f);
    public Color sunsetBottom = new Color(1.00f, 0.55f, 0.28f);
    public Color nightTop = new Color(0.03f, 0.04f, 0.14f);
    public Color nightBottom = new Color(0.12f, 0.15f, 0.28f);

    SpriteRenderer sr;
    Texture2D gradientTex;

    void Awake()
    {
        Instance = this;
        Build();
        if (BiomeManager.Instance != null && BiomeManager.Instance.Current != null)
            ApplyBiome(BiomeManager.Instance.Current);
    }

    void OnEnable() { BiomeManager.BiomeChanged += ApplyBiome; }
    void OnDisable() { BiomeManager.BiomeChanged -= ApplyBiome; }

    void ApplyBiome(BiomeDefinition b)
    {
        if (b == null) return;
        dayTop = b.dayTop; dayBottom = b.dayBottom;
        sunsetTop = b.sunsetTop; sunsetBottom = b.sunsetBottom;
        nightTop = b.nightTop; nightBottom = b.nightBottom;
    }

    void Build()
    {
        const int h = 96;
        gradientTex = new Texture2D(1, h);
        gradientTex.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < h; y++) gradientTex.SetPixel(0, y, Color.white);
        gradientTex.Apply();

        var sp = Sprite.Create(gradientTex, new Rect(0, 0, 1, h), new Vector2(0.5f, 0.5f), 1f);
        var go = new GameObject("SkyGradientSprite", typeof(SpriteRenderer));
        go.transform.SetParent(transform, false);
        go.transform.position = new Vector3(0f, 0f, 5f);
        go.transform.localScale = new Vector3(40f, 30f, 1f);
        sr = go.GetComponent<SpriteRenderer>();
        sr.sprite = sp;
        sr.sortingOrder = -100;
        sr.color = Color.white;
    }

    void Update()
    {
        float n = DayNightController.NightAmount;
        Color top, bottom;
        if (n < 0.5f)
        {
            float t = n * 2f;
            top = Color.Lerp(dayTop, sunsetTop, t);
            bottom = Color.Lerp(dayBottom, sunsetBottom, t);
        }
        else
        {
            float t = (n - 0.5f) * 2f;
            top = Color.Lerp(sunsetTop, nightTop, t);
            bottom = Color.Lerp(sunsetBottom, nightBottom, t);
        }
        if (gradientTex != null)
        {
            int h = gradientTex.height;
            for (int y = 0; y < h; y++)
                gradientTex.SetPixel(0, y, Color.Lerp(bottom, top, y / (float)(h - 1)));
            gradientTex.Apply();
        }
    }
}