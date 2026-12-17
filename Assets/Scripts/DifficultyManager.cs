using UnityEngine;

public enum GoalType { Distance, Energy, Survival }

public class DifficultyManager : MonoBehaviour
{
    public static DifficultyManager Instance { get; private set; }

    public GameDifficulty CurrentLevel { get; private set; } = GameDifficulty.Medium;
    public GoalType CurrentGoalType { get; private set; } = GoalType.Distance;
    public float TargetGoalAmount { get; private set; } = 300f;

    [Header("Speed Curve")]
    [Range(2f, 20f)] public float baseSpeed = 8f;
    [Range(5f, 40f)] public float maxSpeed = 18f;
    [Range(0f, 1f)] public float accelerationPerSecond = 0.12f;

    [Header("Spawn Rate")]
    [Range(0.5f, 5f)] public float startSpawnInterval = 1.9f;
    [Range(0.2f, 3f)] public float minSpawnInterval = 0.85f;

    [Header("Slow-Time Power-Up")]
    [Range(0.1f, 1f)] public float slowTimeFactor = 0.5f;

    public float Elapsed { get; private set; }
    public float SlowFactor { get; private set; } = 1f;
    public PaceDirector Pace;

    public float RawSpeed => Mathf.Min(maxSpeed, baseSpeed + accelerationPerSecond * Elapsed);
    public float GameSpeed => RawSpeed * SlowFactor;
    public float SpeedRatio => GameSpeed / baseSpeed;

    public float SpawnInterval
    {
        get
        {
            float baseInterval = Mathf.Lerp(startSpawnInterval, minSpawnInterval,
                                            Mathf.InverseLerp(baseSpeed, maxSpeed, RawSpeed));
            if (Pace == null) return baseInterval;
            return Pace.Current == PaceDirector.Phase.Calm ? baseInterval * 1.4f : baseInterval;
        }
    }

    void Awake() { Instance = this; }

    void OnEnable()
    {
        GameEvents.RunStarted += ResetRun;
        GameEvents.LevelSelected += SetLevel;
    }
    void OnDisable()
    {
        GameEvents.RunStarted -= ResetRun;
        GameEvents.LevelSelected -= SetLevel;
    }

    public void SetGoal(GoalType goal, float target)
    {
        CurrentGoalType = goal;
        TargetGoalAmount = target;
    }

    public void ApplyLevelOverrides(float baseSpd, float maxSpd, float spawnInt, float ramp)
    {
        if (baseSpd > 0f) baseSpeed = baseSpd;
        if (maxSpd > 0f) maxSpeed = maxSpd;
        if (spawnInt > 0f) startSpawnInterval = spawnInt;
        if (ramp > 0f) accelerationPerSecond = ramp;
        minSpawnInterval = Mathf.Max(0.35f, startSpawnInterval * 0.45f);
    }

    public void SetLevel(GameDifficulty level)
    {
        CurrentLevel = level;
        switch (level)
        {
            case GameDifficulty.Easy:
                baseSpeed = 6f; maxSpeed = 12f; startSpawnInterval = 2.5f; minSpawnInterval = 1.5f;
                break;
            case GameDifficulty.Medium:
                baseSpeed = 8f; maxSpeed = 18f; startSpawnInterval = 1.9f; minSpawnInterval = 0.85f;
                break;
            case GameDifficulty.Hard:
                baseSpeed = 12f; maxSpeed = 24f; startSpawnInterval = 1.2f; minSpawnInterval = 0.5f;
                break;
        }
    }

    public void SetDailyChallenge(int goalTypeInt, int target)
    {
        CurrentLevel = GameDifficulty.Medium;
        baseSpeed = 8f; maxSpeed = 18f; startSpawnInterval = 1.9f; minSpawnInterval = 0.85f;
        CurrentGoalType = (GoalType)goalTypeInt;
        TargetGoalAmount = target;
    }

    void ResetRun() { Elapsed = 0f; SlowFactor = 1f; }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsPlaying)
            Elapsed += Time.deltaTime;
    }

    public void SetSlowTime(bool on) { SlowFactor = on ? slowTimeFactor : 1f; }
}