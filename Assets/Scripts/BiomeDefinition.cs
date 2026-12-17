using UnityEngine;

public enum BiomeShape { City, Jungle, Desert, Ice, Volcano }

[CreateAssetMenu(menuName = "Afterlight/Biome", fileName = "Biome_")]
public class BiomeDefinition : ScriptableObject
{
    [Header("Identity")]
    public string biomeName = "City";
    public int levelIndex = 1;
    public BiomeShape shape = BiomeShape.City;

    [Header("Sky — Day / Sunset / Night")]
    public Color dayTop = new Color(0.30f, 0.42f, 0.78f);
    public Color dayBottom = new Color(0.70f, 0.85f, 1.00f);
    public Color sunsetTop = new Color(0.45f, 0.20f, 0.50f);
    public Color sunsetBottom = new Color(1.00f, 0.55f, 0.28f);
    public Color nightTop = new Color(0.03f, 0.04f, 0.14f);
    public Color nightBottom = new Color(0.12f, 0.15f, 0.28f);

    [Header("Scenery rows")]
    public Color farDay = new Color(0.20f, 0.24f, 0.42f);
    public Color farNight = new Color(0.10f, 0.12f, 0.22f);
    public Color midDay = new Color(0.14f, 0.16f, 0.32f);
    public Color midNight = new Color(0.06f, 0.07f, 0.16f);
    public Color nearDay = new Color(0.08f, 0.09f, 0.20f);
    public Color nearNight = new Color(0.03f, 0.03f, 0.08f);
    public Color foreDay = new Color(0.03f, 0.03f, 0.06f);
    public Color foreNight = new Color(0.01f, 0.01f, 0.03f);

    [Header("Accents")]
    public Color windowWarm = new Color(1f, 0.85f, 0.45f);
    public Color windowCool = new Color(0.7f, 0.85f, 1f);
    public Color neonLine = new Color(0.2f, 1f, 1f);
    public Color horizonGlow = new Color(1f, 0.55f, 0.25f);
    public Color groundColor = new Color(0.10f, 0.08f, 0.16f);
    public Color ambientParticle = new Color(1f, 0.95f, 0.4f, 0.6f);

    [Header("Allowed Obstacles (0=JumpOver, 1=SlideUnder, 2=DodgeAround, 3=FlyingEnemy, 4=FallingHazard)")]
    public int[] allowedObstacles = { 0, 1, 2, 3, 4 };

    [Header("Story")]
    public string levelSubtitle = "";
}