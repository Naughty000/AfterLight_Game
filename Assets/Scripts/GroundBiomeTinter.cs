using UnityEngine;

public class GroundBiomeTinter : MonoBehaviour
{
    SpriteRenderer sr;

    void Start()
    {
        var ground = GameObject.Find("Ground");
        if (ground != null) sr = ground.GetComponent<SpriteRenderer>();
        if (BiomeManager.Instance != null) Apply(BiomeManager.Instance.Current);
    }
    void OnEnable() { BiomeManager.BiomeChanged += Apply; }
    void OnDisable() { BiomeManager.BiomeChanged -= Apply; }

    void Apply(BiomeDefinition b)
    {
        if (sr != null && b != null) sr.color = b.groundColor;
    }
}