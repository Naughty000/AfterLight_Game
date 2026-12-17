using UnityEngine;

// ICE TWIST — slippery ground.
// Adds ice friction: horizontal velocity decays smoothly instead of stopping instantly.
// Activates only when the current biome is Ice.
public class IceSlippery : MonoBehaviour
{
    public float iceFriction = 3.5f;     // units/s decay per second (lower = more slippery)
    public float iceControl = 0.55f;     // input influence multiplier on ice
    public float iceMomentumCarry = 1f;  // how much horizontal velocity carries through a jump

    float currentXVelocity;

    void OnEnable() { GameEvents.RunStarted += OnRunReset; }
    void OnDisable() { GameEvents.RunStarted -= OnRunReset; }
    void OnRunReset() { currentXVelocity = 0f; }

    void Update()
    {
        var player = PlayerController.Instance;
        if (player == null) return;

        var rb = player.GetComponent<Rigidbody2D>();
        if (rb == null) return;

        bool playing = GameManager.Instance != null && GameManager.Instance.IsPlaying;
        bool isIce = BiomeManager.Instance != null
                     && BiomeManager.Instance.Current != null
                     && BiomeManager.Instance.Current.shape == BiomeShape.Ice;

        if (!playing || !isIce)
        {
            currentXVelocity = rb.linearVelocity.x;
            return;
        }

        // Apply player's horizontal input, but with ice control (weaker input response)
        float h = Input.GetAxisRaw("Horizontal");
        float targetXVel = h * player.moveSpeed * DifficultyManager.Instance.SpeedRatio * iceControl;

        // Decay toward target at iceFriction rate when there's no input
        if (Mathf.Abs(h) < 0.01f)
        {
            currentXVelocity = Mathf.MoveTowards(currentXVelocity, 0f, iceFriction * Time.fixedDeltaTime);
        }
        else
        {
            currentXVelocity = Mathf.MoveTowards(currentXVelocity, targetXVel, 12f * Time.fixedDeltaTime);
        }

        // Apply — but player script also writes velocity.x, so we layer this on top
        Vector2 vel = rb.linearVelocity;
        // Only overwrite X with our slippery value if currently in ice mode and player isn't actively changing direction
        if (Mathf.Abs(h) < 0.01f || Mathf.Sign(currentXVelocity) != Mathf.Sign(vel.x))
        {
            vel.x = currentXVelocity;
            rb.linearVelocity = vel;
        }
    }
}