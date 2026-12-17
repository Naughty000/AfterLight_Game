using UnityEngine;

// IMPROVEMENT 5: Finale — the chasing enemy.
// Spawns after the player has gone 150m in Level 5 (Volcano).
// Advances at fixed speed toward the player. If it reaches the player, instant game over.
// Ends when the player reaches the finish line (goal + buffer) or dies.
public class ChasingEnemy : MonoBehaviour
{
    public float startAfterDistance = 150f;
    public float baseSpeed = 6.5f;         // world units per second, moving right
    public float catchupBonus = 0.4f;      // added speed per second of chase
    public float finishLineBuffer = 100f;  // extra metres beyond the goal for the finish
    public float catchRadius = 0.9f;       // how close before it catches the player
    public float lungeRadius = 1.5f;       // radius at which it lunges (visual)

    Transform enemyRoot;
    SpriteRenderer body;
    SpriteRenderer glow;
    SpriteRenderer eye1, eye2;
    SpriteRenderer arm1, arm2;

    float currentX = -20f;
    float chaseTimer = 0f;
    bool active = false;
    bool caught = false;
    float bobT;

    void OnEnable()
    {
        GameEvents.RunStarted += OnRunReset;
    }
    void OnDisable()
    {
        GameEvents.RunStarted -= OnRunReset;
    }
    void OnRunReset()
    {
        active = false;
        caught = false;
        chaseTimer = 0f;
        currentX = -20f;
        if (enemyRoot != null) enemyRoot.gameObject.SetActive(false);
    }

    void Start() { BuildEnemy(); }

    void BuildEnemy()
    {
        enemyRoot = new GameObject("ChasingEnemy").transform;
        enemyRoot.SetParent(transform, false);
        enemyRoot.position = new Vector3(-20f, -2.2f, 0f);
        enemyRoot.gameObject.SetActive(false);

        // Huge dark body
        var bodyGO = Art.Box("EnemyBody", Vector2.zero,
                             new Vector2(2.2f, 3.4f), new Color(0.10f, 0.02f, 0.10f, 1f), 10);
        bodyGO.transform.SetParent(enemyRoot, false);
        bodyGO.transform.localPosition = new Vector3(0f, 1.7f, 0f);
        body = bodyGO.GetComponent<SpriteRenderer>();

        // Red glow behind
        var glowGO = Art.CircleBox("EnemyGlow", Vector2.zero,
                                    new Vector2(4.5f, 4.5f), new Color(1f, 0.15f, 0.15f, 0.30f), 9);
        glowGO.transform.SetParent(enemyRoot, false);
        glowGO.transform.localPosition = new Vector3(0f, 1.7f, 0f);
        glow = glowGO.GetComponent<SpriteRenderer>();

        // Two glowing eyes
        var e1GO = Art.CircleBox("Eye1", Vector2.zero, new Vector2(0.35f, 0.35f),
                                  new Color(1f, 0.2f, 0.2f, 1f), 11);
        e1GO.transform.SetParent(enemyRoot, false);
        e1GO.transform.localPosition = new Vector3(0.4f, 2.4f, 0f);
        eye1 = e1GO.GetComponent<SpriteRenderer>();

        var e2GO = Art.CircleBox("Eye2", Vector2.zero, new Vector2(0.35f, 0.35f),
                                  new Color(1f, 0.2f, 0.2f, 1f), 11);
        e2GO.transform.SetParent(enemyRoot, false);
        e2GO.transform.localPosition = new Vector3(0.9f, 2.4f, 0f);
        eye2 = e2GO.GetComponent<SpriteRenderer>();

        // Reaching arms — long thin bars forward
        var a1GO = Art.Box("Arm1", Vector2.zero, new Vector2(1.6f, 0.35f),
                           new Color(0.15f, 0.05f, 0.15f, 1f), 12);
        a1GO.transform.SetParent(enemyRoot, false);
        a1GO.transform.localPosition = new Vector3(1.3f, 1.6f, 0f);
        arm1 = a1GO.GetComponent<SpriteRenderer>();

        var a2GO = Art.Box("Arm2", Vector2.zero, new Vector2(1.6f, 0.35f),
                           new Color(0.15f, 0.05f, 0.15f, 1f), 12);
        a2GO.transform.SetParent(enemyRoot, false);
        a2GO.transform.localPosition = new Vector3(1.3f, 0.8f, 0f);
        arm2 = a2GO.GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;

        // Only active in Level 5 (Volcano) — currently: last level
        if (LevelManager.Instance == null) return;
        if (LevelManager.Instance.CurrentLevelIndex != 5) return;

        // Activate when player has gone far enough
        float playerDistance = ScoreManager.Instance != null ? ScoreManager.Instance.Distance : 0f;
        if (!active && playerDistance >= startAfterDistance)
        {
            active = true;
            enemyRoot.gameObject.SetActive(true);
            currentX = -18f;   // spawn off-screen left
            if (AudioManager.Instance != null) AudioManager.Instance.PlayHit();   // ominous sound
        }

        if (!active || caught) return;

        chaseTimer += Time.deltaTime;
        bobT += Time.deltaTime * 4f;

        // Enemy advances at baseSpeed + bonus that grows over the chase (tension rises)
        float speed = baseSpeed + chaseTimer * catchupBonus;
        currentX += speed * Time.deltaTime;

        // Bob motion
        float bobY = Mathf.Abs(Mathf.Sin(bobT)) * 0.15f;
        enemyRoot.position = new Vector3(currentX, -2.2f + bobY, 0f);

        // Arm wiggle
        if (arm1 != null)
            arm1.transform.localPosition = new Vector3(1.3f + Mathf.Sin(bobT * 3f) * 0.15f, 1.6f, 0f);
        if (arm2 != null)
            arm2.transform.localPosition = new Vector3(1.3f + Mathf.Sin(bobT * 3f + 1.2f) * 0.15f, 0.8f, 0f);

        // Eye pulse
        if (eye1 != null && eye2 != null)
        {
            float p = 0.6f + 0.4f * Mathf.Sin(Time.time * 8f);
            eye1.color = new Color(1f, 0.2f * p, 0.2f * p, 1f);
            eye2.color = new Color(1f, 0.2f * p, 0.2f * p, 1f);
        }

        // Glow pulse
        if (glow != null)
        {
            float p = 0.55f + 0.45f * Mathf.Sin(Time.time * 3f);
            glow.color = new Color(1f, 0.15f, 0.15f, 0.20f + 0.15f * p);
        }

        // Check if caught the player
        if (PlayerController.Instance != null)
        {
            float enemyFront = currentX + 1.0f;
            float playerX = PlayerController.Instance.transform.position.x;
            if (enemyFront >= playerX - catchRadius)
            {
                caught = true;
                // Instant game over — even with lives left
                if (PlayerHealth.Instance != null)
                    PlayerHealth.Instance.TakeHit();   // still calls TakeHit, but...
                // Force run end
                GameEvents.RaiseRunEnded();
                Debug.Log("[Chase] CAUGHT! Game over.");
            }
        }
    }
}