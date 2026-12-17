using UnityEngine;

public class PowerUpPickup : MonoBehaviour
{
    public PowerUpType type;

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
        rb.MovePosition(rb.position + Vector2.left * DifficultyManager.Instance.GameSpeed * Time.fixedDeltaTime);
        transform.Rotate(0f, 0f, 90f * Time.fixedDeltaTime);
        if (rb.position.x < -14f) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;
        if (!other.CompareTag("Player")) return;   // ← Lecture 11 §4.3

        collected = true;

        PowerUpController.Instance.Activate(type);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayPowerUp();

        if (ParticleManager.Instance != null)
            ParticleManager.Instance.SpawnBurst(transform.position, new Color(0.2f, 1f, 1f), 25);

        Destroy(gameObject);
    }
}