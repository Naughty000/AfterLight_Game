using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }

    [Header("Jump")]
    [Tooltip("Initial vertical velocity (m/s). Fixed-height jump — VelocityChange semantics.")]
    [Range(4f, 25f)] public float jumpVelocity = 12f;

    [Tooltip("Distance below the player's feet to look for ground.")]
    [Range(0.2f, 1.5f)] public float groundCheckDistance = 0.65f;

    [Header("Movement")]
    [Tooltip("Horizontal speed in m/s at baseSpeed.")]
    [Range(1f, 15f)] public float moveSpeed = 5f;

    [Header("Play Area")]
    [Tooltip("Leftmost X the player can reach.")]
    public float minX = -6.5f;

    [Tooltip("Rightmost X the player can reach.")]
    public float maxX = -1.5f;

    [Header("Slide")]
    [Tooltip("Seconds the slide pose lasts after pressing Slide.")]
    [Range(0.2f, 2f)] public float slideDuration = 0.6f;

    Rigidbody2D rb;
    BoxCollider2D box;
    Vector3 startPos;
    float slideTimer;
    bool wasGrounded = true;

    bool jumpQueued;
    bool slideQueued;

    void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();
        startPos = transform.position;
    }

    void OnEnable() { GameEvents.RunStarted += ResetRun; }
    void OnDisable() { GameEvents.RunStarted -= ResetRun; }

    void ResetRun()
    {
        transform.position = startPos;
        rb.linearVelocity = Vector2.zero;
        slideTimer = 0f;
        wasGrounded = true;
        jumpQueued = false;
        slideQueued = false;
        ApplySlideShape(false);
    }

    void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            jumpQueued = true;

        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            slideQueued = true;
    }

    void FixedUpdate()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
        {
            jumpQueued = false;
            slideQueued = false;
            return;
        }

        float dt = Time.fixedDeltaTime;
        bool grounded = IsGrounded();

        if (grounded && !wasGrounded)
        {
            if (ParticleManager.Instance != null)
                ParticleManager.Instance.SpawnBurst(transform.position + Vector3.down * 0.4f, new Color(0.7f, 0.7f, 0.7f), 10);
        }
        wasGrounded = grounded;

        if (jumpQueued && grounded && slideTimer <= 0f) TriggerJump();
        jumpQueued = false;

        if (slideQueued && grounded) TriggerSlide();
        slideQueued = false;

        if (slideTimer > 0f)
        {
            slideTimer -= dt;
            ApplySlideShape(true);
        }
        else
        {
            ApplySlideShape(false);
        }

        float h = Input.GetAxisRaw("Horizontal");

        // ICE TWIST — let IceSlippery.cs control horizontal velocity when in Ice biome
        bool isIce = BiomeManager.Instance != null
                     && BiomeManager.Instance.Current != null
                     && BiomeManager.Instance.Current.shape == BiomeShape.Ice;

        if (!isIce)
        {
            Vector2 vel = rb.linearVelocity;
            vel.x = h * moveSpeed * DifficultyManager.Instance.SpeedRatio;
            rb.linearVelocity = vel;
        }
        // else: IceSlippery.cs handles horizontal velocity with friction/momentum

        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x, minX, maxX);
        transform.position = p;
    }

    public void TriggerJump()
    {
        if (IsGrounded() && slideTimer <= 0f)
        {
            Vector2 v = rb.linearVelocity;
            v.y = jumpVelocity;
            rb.linearVelocity = v;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayJump();
            if (Missions.Instance != null) Missions.Instance.RecordJump();
        }
    }

    public void TriggerSlide()
    {
        if (IsGrounded())
        {
            slideTimer = slideDuration;
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySlide();
        }
    }

    void ApplySlideShape(bool sliding)
    {
        if (box == null) return;
        if (sliding)
        {
            box.size = new Vector2(0.7f, 0.4f);
            box.offset = new Vector2(0f, -0.25f);
        }
        else
        {
            box.size = new Vector2(0.7f, 0.9f);
            box.offset = Vector2.zero;
        }
    }

    bool IsGrounded()
    {
        RaycastHit2D[] hits = Physics2D.RaycastAll(
            transform.position,
            Vector2.down,
            groundCheckDistance,
            Layers.GroundMask);
        for (int i = 0; i < hits.Length; i++)
            if (hits[i].collider != null) return true;
        return false;
    }
}