using UnityEngine;

public class EnergyCell : MonoBehaviour
{
    [Header("Magnet Pull")]
    [Tooltip("Radius (world units) within which the magnet power-up pulls this cell.")]
    [Range(1f, 15f)] public float magnetRadius = 6f;

    [Tooltip("Pull speed (m/s) toward the player while magnet is active.")]
    [Range(2f, 30f)] public float magnetSpeed = 14f;

    Rigidbody2D rb;
    bool collected;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }
    }

    void FixedUpdate()
    {
        if (collected || !GameManager.Instance.IsPlaying || rb == null) return;

        var player = PlayerController.Instance;
        bool pulled = PowerUpController.Instance.IsActive(PowerUpType.Magnet)
                      && player != null
                      && Vector2.Distance(rb.position, player.transform.position) < magnetRadius;

        if (pulled)
            rb.MovePosition(Vector2.MoveTowards(rb.position, player.transform.position,
                                                magnetSpeed * Time.fixedDeltaTime));
        else
            rb.MovePosition(rb.position + Vector2.left * DifficultyManager.Instance.GameSpeed * Time.fixedDeltaTime);

        if (rb.position.x < -14f)
        {
            if (ScoreManager.Instance != null) ScoreManager.Instance.ResetCombo();
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;
        if (!other.CompareTag("Player")) return;

        collected = true;

        GameEvents.RaiseEnergyCollected();
        if (AudioManager.Instance != null) AudioManager.Instance.PlayCoin();

        if (ParticleManager.Instance != null)
            ParticleManager.Instance.SpawnBurst(transform.position, new Color(1f, 0.9f, 0.2f), 15);

        Destroy(gameObject);
    }
}