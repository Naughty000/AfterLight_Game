using System.Collections.Generic;
using UnityEngine;

public class StarField : MonoBehaviour
{
    public int starCount = 60;

    struct Star { public SpriteRenderer sr; public float baseAlpha; public float phase; public float speed; }
    readonly List<Star> stars = new List<Star>();

    class Shot { public Transform t; public SpriteRenderer sr; public Vector2 vel; public float life; public float maxLife; }
    readonly List<Shot> shots = new List<Shot>();

    float shotTimer;

    void Start()
    {
        for (int i = 0; i < starCount; i++)
        {
            float s = Random.Range(0.04f, 0.13f);
            var pos = new Vector2(Random.Range(-14f, 14f), Random.Range(-2.2f, 5.2f));
            var go = Art.Box("Star", pos, new Vector2(s, s), new Color(1f, 1f, 1f, 0f), -90);
            go.transform.SetParent(transform);
            stars.Add(new Star
            {
                sr = go.GetComponent<SpriteRenderer>(),
                baseAlpha = Random.Range(0.5f, 0.95f),
                phase = Random.value * 6.28f,
                speed = Random.Range(1.2f, 2.8f)
            });
        }
    }

    void Update()
    {
        float night = DayNightController.NightAmount;
        float t = Time.time;

        for (int i = 0; i < stars.Count; i++)
        {
            var s = stars[i];
            float twinkle = 0.5f + 0.5f * Mathf.Sin(t * s.speed + s.phase);
            s.sr.color = new Color(1f, 1f, 1f, s.baseAlpha * (0.35f + 0.65f * twinkle) * night);
        }

        // Shooting stars at night
        shotTimer -= Time.deltaTime;
        if (shotTimer <= 0f && night > 0.4f)
        {
            shotTimer = Random.Range(3f, 7f);
            if (shots.Count < 3) SpawnShot();
        }

        for (int i = shots.Count - 1; i >= 0; i--)
        {
            var sh = shots[i];
            sh.life -= Time.deltaTime;
            sh.t.position += (Vector3)(sh.vel * Time.deltaTime);
            float k = Mathf.Clamp01(sh.life / sh.maxLife);
            sh.sr.color = new Color(1f, 1f, 1f, k * night);
            if (sh.life <= 0f)
            {
                Destroy(sh.t.gameObject);
                shots.RemoveAt(i);
            }
        }
    }

    void SpawnShot()
    {
        var go = Art.Box("Shot", new Vector2(Random.Range(-14f, 14f), Random.Range(1f, 5f)),
                         new Vector2(0.14f, 0.14f), Color.white, -89);
        go.transform.SetParent(transform);
        var sr = go.GetComponent<SpriteRenderer>();
        sr.color = new Color(1f, 1f, 1f, 0f);
        shots.Add(new Shot
        {
            t = go.transform,
            sr = sr,
            vel = new Vector2(Random.Range(6f, 10f), Random.Range(-3f, -2f)),
            life = 1.2f,
            maxLife = 1.2f
        });
    }
}