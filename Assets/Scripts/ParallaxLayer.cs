using System.Collections.Generic;
using UnityEngine;

// Lecture 1 Aesthetics: depth via parallax.
// Scrolls a set of child transforms left at a speed relative to game speed; wraps around when off-screen.
public class ParallaxLayer : MonoBehaviour
{
    public float speedFactor = 1f;      // 1 = full game speed; 0.05 = very far away
    public float wrapWidth = 28f;       // width of the loop region
    public float leftEdge = -14f;       // when a child crosses this x, wrap it right
    public float yBase = 0f;
    public float scrollYNoise = 0f;     // optional vertical wobble
    public float noisePhase = 0f;

    readonly List<Transform> items = new List<Transform>();

    public void Register(Transform t) { items.Add(t); }

    void Update()
    {
        bool playing = GameManager.Instance != null && GameManager.Instance.IsPlaying;
        float gameSpeed = playing && DifficultyManager.Instance != null
            ? DifficultyManager.Instance.GameSpeed
            : 0.6f;   // gentle drift in menu so the world is alive

        float dt = Time.deltaTime;
        float moveX = gameSpeed * speedFactor * dt;

        float yWobble = scrollYNoise > 0f ? Mathf.Sin(Time.time * 1.3f + noisePhase) * scrollYNoise * dt : 0f;

        foreach (var t in items)
        {
            if (t == null) continue;
            Vector3 p = t.position;
            p.x -= moveX;
            if (p.x < leftEdge) p.x += wrapWidth;
            if (yWobble != 0f) p.y += yWobble;
            t.position = p;
        }
    }
}