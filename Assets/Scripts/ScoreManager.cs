using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    public float Distance { get; private set; }
    public int Energy { get; private set; }
    public float BestDistance { get; private set; }
    public bool NewBest { get; private set; }
    public bool IsDailyChallenge { get; private set; } = false;

    public int ComboCount { get; private set; }
    public int Multiplier { get; private set; } = 1;

    // Lecture 13 §4: playtest timestamps
    float runStartTime = -1f;
    float firstHitTime = -1f;

    // Filled by Obstacle subclasses via RecordHit; consumed by StatsStore in FinalizeRun.
    readonly System.Collections.Generic.List<string> hitKinds = new System.Collections.Generic.List<string>();
    public void RecordHit(string kind)
    {
        hitKinds.Add(kind);
        if (firstHitTime < 0f) firstHitTime = Time.time;   // first hit of this run
    }

    void Awake() { Instance = this; }

    void OnEnable()
    {
        GameEvents.RunStarted += ResetRun;
        GameEvents.EnergyCollected += OnEnergy;
        GameEvents.LifeLost += OnHit;
        GameEvents.NearMiss += OnNearMiss;
        GameEvents.LevelSelected += OnLevelSelected;
    }
    void OnDisable()
    {
        GameEvents.RunStarted -= ResetRun;
        GameEvents.EnergyCollected -= OnEnergy;
        GameEvents.LifeLost -= OnHit;
        GameEvents.NearMiss -= OnNearMiss;
        GameEvents.LevelSelected -= OnLevelSelected;
    }

    void OnLevelSelected(GameDifficulty level) { IsDailyChallenge = false; }

    void ResetRun()
    {
        Distance = 0f; Energy = 0; NewBest = false;
        ResetCombo();
        hitKinds.Clear();
        runStartTime = Time.time;
        firstHitTime = -1f;
    }

    public void SetDailyChallengeMode() { IsDailyChallenge = true; }

    void OnEnergy()
    {
        ComboCount++;
        Multiplier = Mathf.Clamp(1 + (ComboCount / 5), 1, 5);
        Energy += Multiplier;
    }

    void OnHit(int livesLeft) { ResetCombo(); }
    void OnNearMiss() { Energy += 5; }

    public void ResetCombo() { ComboCount = 0; Multiplier = 1; }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsPlaying)
        {
            Distance += DifficultyManager.Instance.GameSpeed * Time.deltaTime;

            var diff = DifficultyManager.Instance;
            bool won = false;

            switch (diff.CurrentGoalType)
            {
                case GoalType.Distance: if (Distance >= diff.TargetGoalAmount) won = true; break;
                case GoalType.Energy: if (Energy >= diff.TargetGoalAmount) won = true; break;
                case GoalType.Survival: if (diff.Elapsed >= diff.TargetGoalAmount) won = true; break;
            }

            if (won) GameEvents.RaiseRunWon();
        }
    }

    public void FinalizeRun()
    {
        NewBest = HighScoreStorage.TrySave(Distance, DifficultyManager.Instance.CurrentLevel, IsDailyChallenge);
        BestDistance = HighScoreStorage.Load(DifficultyManager.Instance.CurrentLevel, IsDailyChallenge);

        if (!IsDailyChallenge)
        {
            HighScoreStorage.AddEnergy(Energy);
        }

        // Lecture 13 §4: compute playtest timings
        float duration = runStartTime > 0f ? Mathf.Max(0f, Time.time - runStartTime) : 0f;
        float firstHitRel = firstHitTime > 0f ? Mathf.Max(0f, firstHitTime - runStartTime) : -1f;

        StatsStore.RecordRun(Distance, Energy, NewBest, hitKinds, firstHitRel, duration);
    }
}