using System.Collections.Generic;
using UnityEngine;

// Foreground dust motes that float in front of the world (sorting order high, low alpha).
public class BackgroundDust : MonoBehaviour
{
    public int dustCount = 30;
    class Dust { public Transform t; public Vector2 home; public float phase; public float speed; }
    readonly List<Dust> dust = new List<Dust>();

    void Start()
    {
        for (int i = 0; i < dustCount; i++)
        {
            float size = Random.Range(0.03f, 0.08f);
            var home = new Vector2(Random.Range(-14f, 14f), Random.Range(-2.5f, 4.8f));
            var go = Art.Box("Dust", home, new Vector2(size, size), new Color(1f, 1f, 1f, 0.12f), 15);
            go.transform.SetParent(transform);
            dust.Add(new Dust { t = go.transform, home = home, phase = Random.value * 6.28f, speed = Random.Range(0.2f, 0.6f) });
        }
    }

    void Update()
    {
        float t = Time.time;
        float gameSpeed = (GameManager.Instance != null && GameManager.Instance.IsPlaying && DifficultyManager.Instance != null)
                          ? DifficultyManager.Instance.GameSpeed : 0.5f;

        for (int i = 0; i < dust.Count; i++)
        {
            var d = dust[i];
            Vector3 p = d.t.position;
            p.x -= gameSpeed * 0.25f * Time.deltaTime;
            p.y = d.home.y + Mathf.Sin(t * d.speed + d.phase) * 0.3f;
            if (p.x < -14f) p.x += 28f;
            d.t.position = p;

            // Dust is visible mostly at night
            var sr = d.t.GetComponent<SpriteRenderer>();
            if (sr != null)
                sr.color = new Color(1f, 1f, 1f, 0.05f + 0.12f * DayNightController.NightAmount);
        }
    }
}