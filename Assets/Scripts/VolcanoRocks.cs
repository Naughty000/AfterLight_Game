using System.Collections.Generic;
using UnityEngine;

// VOLCANO TWIST — falling rocks.
// A warning marker appears at a ground position; 1.2s later a boulder drops there.
// Activates only when the current biome is Volcano.
public class VolcanoRocks : MonoBehaviour
{
    public float spawnInterval = 3.5f;
    public float warningTime = 1.2f;
    public float groundY = -3f;
    public float fallSpeed = 18f;
    public float hitRadius = 0.9f;

    readonly List<Rock> rocks = new List<Rock>();
    readonly List<Warning> warnings = new List<Warning>();

    float timer;

    class Rock { public Transform t; public float spawnY; }
    class Warning { public Transform t; public float timer; public float x; public SpriteRenderer sr; }

    void OnEnable() { GameEvents.RunStarted += OnRunReset; }
    void OnDisable() { GameEvents.RunStarted -= OnRunReset; }
    void OnRunReset() { ClearAll(); timer = spawnInterval; }

    void ClearAll()
    {
        foreach (var r in rocks) if (r.t != null) Destroy(r.t.gameObject);
        foreach (var w in warnings) if (w.t != null) Destroy(w.t.gameObject);
        rocks.Clear(); warnings.Clear();
    }

    void Update()
    {
        bool playing = GameManager.Instance != null && GameManager.Instance.IsPlaying;
        bool isVolcano = BiomeManager.Instance != null
                         && BiomeManager.Instance.Current != null
                         && BiomeManager.Instance.Current.shape == BiomeShape.Volcano;

        if (!playing || !isVolcano)
        {
            if (warnings.Count > 0 || rocks.Count > 0) ClearAll();
            return;
        }

        // Tick warnings
        for (int i = warnings.Count - 1; i >= 0; i--)
        {
            var w = warnings[i];
            if (w.t == null) { warnings.RemoveAt(i); continue; }
            w.timer -= Time.deltaTime;

            // Blink warning faster as timer approaches 0
            if (w.sr != null)
            {
                float blink = Mathf.Sin(Time.time * (8f + (1f - w.timer / warningTime) * 30f)) > 0f ? 1f : 0.3f;
                w.sr.color = new Color(1f, 0.25f, 0.15f, blink * 0.85f);
            }

            if (w.timer <= 0f)
            {
                SpawnRock(w.x);
                Destroy(w.t.gameObject);
                warnings.RemoveAt(i);
            }
        }

        // Update falling rocks
        for (int i = rocks.Count - 1; i >= 0; i--)
        {
            var r = rocks[i];
            if (r.t == null) { rocks.RemoveAt(i); continue; }

            r.t.position += Vector3.down * fallSpeed * Time.deltaTime;

            // Landed?
            if (r.t.position.y <= groundY)
            {
                if (ParticleManager.Instance != null)
                    ParticleManager.Instance.SpawnBurst(r.t.position, new Color(1f, 0.4f, 0.15f), 18);
                if (CameraShake.Instance != null) CameraShake.Instance.Shake();

                // Damage player if close
                if (PlayerController.Instance != null)
                {
                    float dx = Mathf.Abs(r.t.position.x - PlayerController.Instance.transform.position.x);
                    if (dx < hitRadius)
                    {
                        if (PlayerHealth.Instance != null)
                            PlayerHealth.Instance.TakeHit();
                    }
                }

                Destroy(r.t.gameObject);
                rocks.RemoveAt(i);
            }
        }

        // Spawn warnings
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = spawnInterval * Random.Range(0.8f, 1.3f);
            SpawnWarning();
        }
    }

    void SpawnWarning()
    {
        // Pick an x near the player's reachable zone
        float x = Random.Range(-5f, -1.5f);

        // Ground marker — pulsing red diamond
        var go = Art.Box("RockWarning", new Vector2(x, groundY + 0.15f),
                         new Vector2(0.8f, 0.3f), new Color(1f, 0.25f, 0.15f, 0.85f), 20);
        go.transform.SetParent(transform, false);

        warnings.Add(new Warning
        {
            t = go.transform,
            timer = warningTime,
            x = x,
            sr = go.GetComponent<SpriteRenderer>()
        });
    }

    void SpawnRock(float x)
    {
        // Boulder falls from top of screen
        var go = Art.CircleBox("FallingRock", new Vector2(x, 6f),
                               new Vector2(0.9f, 0.9f), new Color(0.35f, 0.15f, 0.10f), 15);
        go.transform.SetParent(transform, false);
        rocks.Add(new Rock { t = go.transform, spawnY = 6f });
    }
}