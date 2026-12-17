using UnityEngine;

public class ScrollingDecor : MonoBehaviour
{
    Transform[] stripes;
    Transform[] foregroundSpecks;

    BiomeShape lastShape = (BiomeShape)(-1);

    void Start() { Rebuild(); }

    void Update()
    {
        var shape = BiomeManager.Instance != null && BiomeManager.Instance.Current != null
            ? BiomeManager.Instance.Current.shape : BiomeShape.City;
        if (shape != lastShape) Rebuild();

        bool playing = GameManager.Instance != null && GameManager.Instance.IsPlaying;
        float speed = playing && DifficultyManager.Instance != null ? DifficultyManager.Instance.GameSpeed : 0.6f;

        if (stripes != null)
            foreach (var t in stripes)
            {
                if (t == null) continue;
                Vector3 p = t.position;
                p.x -= speed * Time.deltaTime;
                if (p.x < -13f) p.x += stripes.Length * 2.0f;
                t.position = p;
            }

        if (foregroundSpecks != null)
            foreach (var t in foregroundSpecks)
            {
                if (t == null) continue;
                Vector3 p = t.position;
                p.x -= speed * 1.3f * Time.deltaTime;
                if (p.x < -14f) p.x += 30f;
                t.position = p;
            }
    }

    void Rebuild()
    {
        // Null-guard: on the first call, stripes/foregroundSpecks are still null
        if (stripes != null)
            foreach (var t in stripes) if (t != null) Destroy(t.gameObject);
        if (foregroundSpecks != null)
            foreach (var t in foregroundSpecks) if (t != null) Destroy(t.gameObject);

        var shape = BiomeManager.Instance != null && BiomeManager.Instance.Current != null
            ? BiomeManager.Instance.Current.shape : BiomeShape.City;
        lastShape = shape;

        var biome = BiomeManager.Instance != null ? BiomeManager.Instance.Current : null;
        Color stripeCol = biome != null
            ? new Color(biome.neonLine.r, biome.neonLine.g, biome.neonLine.b, 0.25f)
            : new Color(1f, 1f, 1f, 0.18f);

        Color speckCol = biome != null ? biome.ambientParticle : new Color(0.8f, 0.9f, 1f, 0.35f);
        speckCol.a = 0.30f;

        stripes = new Transform[14];
        for (int i = 0; i < stripes.Length; i++)
        {
            var g = Art.Box("Stripe", new Vector2(-12f + i * 2.0f, -3.35f),
                            new Vector2(1.2f, 0.06f), stripeCol, 2);
            g.transform.SetParent(transform, false);
            stripes[i] = g.transform;
        }

        foregroundSpecks = new Transform[10];
        for (int i = 0; i < foregroundSpecks.Length; i++)
        {
            var g = Art.Box("Speck", new Vector2(-13f + i * 2.8f, Random.Range(-2.9f, -2.7f)),
                            Vector2.one * 0.06f, speckCol, 16);
            g.transform.SetParent(transform, false);
            foregroundSpecks[i] = g.transform;
        }
    }
}