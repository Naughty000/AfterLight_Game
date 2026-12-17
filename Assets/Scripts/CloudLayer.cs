using System.Collections.Generic;
using UnityEngine;

// Slow ambient clouds — separate from game speed (they move on their own, not with the player).
public class CloudLayer : MonoBehaviour
{
    public int cloudCount = 5;
    public float driftSpeed = 0.4f;

    class Cloud { public Transform t; public float speed; }
    readonly List<Cloud> clouds = new List<Cloud>();

    void Start()
    {
        for (int i = 0; i < cloudCount; i++)
        {
            float w = Random.Range(2.5f, 4.5f);
            float h = Random.Range(0.6f, 1.0f);
            var pos = new Vector2(Random.Range(-14f, 14f), Random.Range(1.5f, 4.2f));
            var go = Art.Box("Cloud", pos, new Vector2(w, h), new Color(1f, 1f, 1f, 0.08f), -40);
            go.transform.SetParent(transform);
            clouds.Add(new Cloud { t = go.transform, speed = driftSpeed * Random.Range(0.7f, 1.3f) });
        }
    }

    void Update()
    {
        float night = DayNightController.NightAmount;
        foreach (var c in clouds)
        {
            if (c.t == null) continue;
            Vector3 p = c.t.position;
            p.x -= c.speed * Time.deltaTime;
            if (p.x < -15f) p.x += 30f;
            c.t.position = p;

            var sr = c.t.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                // Clouds fade to near-invisible at night
                float a = Mathf.Lerp(0.12f, 0.03f, night);
                sr.color = new Color(1f, 1f, 1f, a);
            }
        }
    }
}