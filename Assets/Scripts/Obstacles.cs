using UnityEngine;

public enum ObstacleKind { JumpOver, SlideUnder, DodgeAround, FlyingEnemy, FallingHazard }

public abstract class Obstacle : MonoBehaviour
{
    public abstract ObstacleKind Kind { get; }
    public abstract Sprite GetSkinSprite(int frame);
    public string KindName => Kind.ToString();

    protected Rigidbody2D rb;

    bool nearMissTriggered;
    bool hitByPlayer;
    Transform skinTf;
    SpriteRenderer skinSr;
    SpriteRenderer originalSr;
    SpriteRenderer warning;
    Vector3 baseSize;

    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        originalSr = GetComponent<SpriteRenderer>();
        if (originalSr != null)
        {
            baseSize = originalSr.sprite.bounds.size;
            originalSr.forceRenderingOff = true;
        }

        var go = new GameObject("Skin", typeof(SpriteRenderer));
        skinTf = go.transform;
        skinTf.SetParent(transform, false);
        skinTf.localScale = baseSize;
        skinSr = go.GetComponent<SpriteRenderer>();
        skinSr.sortingOrder = 2;
        skinSr.sprite = GetSkinSprite(0);

        warning = new GameObject("Warning", typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
        warning.sprite = HurdleSkins.SpriteFor(ObstacleKind.JumpOver, 99);
        warning.sortingOrder = 8;
    }

    protected virtual void FixedUpdate()
    {
        if (!GameManager.Instance.IsPlaying) return;
        Tick(Time.fixedDeltaTime);
    }

    protected virtual void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;
        UpdateSkin();
        UpdateWarning();
        CheckNearMiss();
        if (transform.position.x < -14f) Destroy(gameObject);
    }

    protected abstract void Tick(float dt);

    protected void MoveLeft(float dt)
    {
        if (rb == null) return;
        rb.MovePosition(rb.position + Vector2.left * DifficultyManager.Instance.GameSpeed * dt);
    }

    void UpdateSkin()
    {
        if (skinSr == null) return;
        if (Kind == ObstacleKind.FlyingEnemy)
            skinSr.sprite = GetSkinSprite((int)(Time.time * 20f) % 2);
    }

    void UpdateWarning()
    {
        if (warning == null) return;
        Camera cam = Camera.main;
        if (cam == null) return;
        float edge = cam.orthographicSize * cam.aspect;
        bool coming = transform.position.x > edge;
        warning.enabled = coming && Mathf.Sin(Time.time * 18f) > -0.3f;
        warning.transform.position = new Vector3(edge - 0.6f, Mathf.Min(transform.position.y, 2.5f), 0f);
        warning.transform.localScale = Vector3.one * (0.6f + 0.1f * Mathf.Sin(Time.time * 12f));
    }

    void CheckNearMiss()
    {
        if (nearMissTriggered || PlayerController.Instance == null) return;
        Vector2 me = transform.position, pl = PlayerController.Instance.transform.position;
        if (me.x < pl.x && me.x > pl.x - 1.5f && Vector2.Distance(me, pl) < 1.2f)
        {
            nearMissTriggered = true;
            GameEvents.RaiseNearMiss();
            if (AudioManager.Instance != null) AudioManager.Instance.PlayCoin();
            if (ParticleManager.Instance != null)
                ParticleManager.Instance.SpawnBurst(transform.position, Color.cyan, 10);
        }
    }

    // Lecture 21 §2: the obstacle (source) reports the hit; the target's IHittable decides what it does.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (hitByPlayer) return;
        var target = other.GetComponent<IHittable>();
        if (target == null) return;

        hitByPlayer = true;
        target.OnPlayerHit(this);      // lecture's Bullet → IDamageable.TakeDamage pattern
        HitPlayer(target as PlayerHealth);
    }

    // Side effects of a hit — called after the target has decided whether to take damage.
    // Kept as a separate method so a future subclass can override feedback without
    // touching the dispatch path (Lecture 21 §1: virtual / override / base).
    protected virtual void HitPlayer(PlayerHealth health)
    {
        if (ScoreManager.Instance != null) ScoreManager.Instance.RecordHit(KindName);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayHit();
        if (CameraShake.Instance != null) CameraShake.Instance.Shake();
        if (ParticleManager.Instance != null)
            ParticleManager.Instance.SpawnBurst(transform.position, new Color(1f, 0.4f, 0.2f), 20);
    }

    void OnDestroy()
    {
        if (warning != null) Destroy(warning.gameObject);
    }
}

// ---------- Concrete obstacle types (unchanged) ----------

public class JumpOverObstacle : Obstacle
{
    public override ObstacleKind Kind => ObstacleKind.JumpOver;
    protected override void Tick(float dt)
    {
        MoveLeft(dt);
        transform.Rotate(0f, 0f, -180f * dt);
    }
    public override Sprite GetSkinSprite(int frame) => HurdleSkins.SpriteFor(ObstacleKind.JumpOver, frame);
}

public class SlideUnderObstacle : Obstacle
{
    public override ObstacleKind Kind => ObstacleKind.SlideUnder;
    protected override void Tick(float dt) => MoveLeft(dt);
    public override Sprite GetSkinSprite(int frame) => HurdleSkins.SpriteFor(ObstacleKind.SlideUnder, frame);
}

public class DodgeAroundObstacle : Obstacle
{
    public override ObstacleKind Kind => ObstacleKind.DodgeAround;
    protected override void Tick(float dt) => MoveLeft(dt);
    public override Sprite GetSkinSprite(int frame) => HurdleSkins.SpriteFor(ObstacleKind.DodgeAround, frame);
}

public class FlyingEnemyObstacle : Obstacle
{
    float bobTime;
    public override ObstacleKind Kind => ObstacleKind.FlyingEnemy;
    protected override void Tick(float dt)
    {
        bobTime += dt * 5f;
        float yBob = Mathf.Sin(bobTime) * 0.01f;
        if (rb != null)
        {
            Vector2 target = rb.position + Vector2.left * DifficultyManager.Instance.GameSpeed * dt
                                          + Vector2.up * yBob;
            rb.MovePosition(target);
        }
    }
    public override Sprite GetSkinSprite(int frame) => HurdleSkins.SpriteFor(ObstacleKind.FlyingEnemy, frame);
}

public class FallingHazardObstacle : Obstacle
{
    public override ObstacleKind Kind => ObstacleKind.FallingHazard;
    protected override void Tick(float dt)
    {
        if (rb == null) return;
        Vector2 p = rb.position;
        p.x -= DifficultyManager.Instance.GameSpeed * dt;
        float landY = SpawnFactory.Instance.groundTop + 0.75f;
        p.y = Mathf.MoveTowards(p.y, landY, DifficultyManager.Instance.GameSpeed * 0.825f * dt);
        rb.MovePosition(p);
    }
    public override Sprite GetSkinSprite(int frame) => HurdleSkins.SpriteFor(ObstacleKind.FallingHazard, frame);
}