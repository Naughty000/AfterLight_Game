using UnityEngine;

public class PlayerHealth : MonoBehaviour, IHittable
{
    public static PlayerHealth Instance { get; private set; }

    public int Lives { get; private set; } = 3;

    [Header("Invulnerability")]
    [Tooltip("Seconds of invulnerability after taking a surviving hit.")]
    [Range(0.5f, 3f)] public float invulnerabilityTime = 1.5f;
    float invulnTimer = 0f;

    [Header("Knockback (Lecture 11 §5 — Impulse)")]
    [Tooltip("Upward velocity applied to the player on a surviving hit (m/s).")]
    [Range(0f, 15f)] public float knockbackUp = 6f;

    [Tooltip("Leftward velocity applied to the player on a surviving hit (m/s).")]
    [Range(0f, 10f)] public float knockbackLeft = 3f;

    SpriteRenderer sr;
    Rigidbody2D rb;

    void Awake()
    {
        Instance = this;
        sr = GetComponentInChildren<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    void OnEnable() { GameEvents.RunStarted += ResetRun; }
    void OnDisable() { GameEvents.RunStarted -= ResetRun; }

    void ResetRun()
    {
        Lives = HighScoreStorage.HasExtraLife() ? 4 : 3;
        invulnTimer = 0f;
        if (sr != null) sr.color = new Color(0.2f, 0.9f, 0.9f, 1f);
    }

    void Update()
    {
        if (invulnTimer > 0f)
        {
            invulnTimer -= Time.deltaTime;
            if (sr != null) sr.enabled = !sr.enabled;
            if (invulnTimer <= 0f && sr != null) sr.enabled = true;
        }
    }

    public void OnPlayerHit(Obstacle source)
    {
        TakeHit();
    }

    public void TakeHit()
    {
        if (invulnTimer > 0f) return;
        if (PowerUpController.Instance.TryAbsorbHit()) return;

        Lives = Mathf.Max(0, Lives - 1);
        GameEvents.RaiseLifeLost(Lives);

        if (Lives <= 0)
        {
            GameEvents.RaiseRunEnded();
        }
        else
        {
            invulnTimer = invulnerabilityTime;

            if (rb != null)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                rb.AddForce(new Vector2(-knockbackLeft, knockbackUp), ForceMode2D.Impulse);
            }
        }
    }
}