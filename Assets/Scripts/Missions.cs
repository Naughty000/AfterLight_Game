using System.Collections.Generic;
using UnityEngine;

// IMPROVEMENT 4: Missions
// Tracks secondary objectives during runs. Each completed mission awards energy.
// Progress + completed status saved in PlayerPrefs.
public class Missions : MonoBehaviour
{
    public static Missions Instance { get; private set; }

    public enum MissionKind
    {
        CollectCoinsNoHit,   // collect N energy without losing a life
        CloseCalls,          // trigger N near-misses
        ReachDistance,       // reach N metres
        WinWithoutHit,       // win the level without losing a life
        ComboKing,           // hit ×5 multiplier
        AirTime,             // perform N jumps
        PerfectRun,          // win without any life lost
    }

    [System.Serializable]
    public class MissionDef
    {
        public MissionKind kind;
        public string title;
        public string description;
        public int target;
        public int reward;
        public string id;   // for PlayerPrefs key
    }

    public MissionDef[] missionPool =
    {
        new MissionDef { kind = MissionKind.CollectCoinsNoHit, id = "collect30", title = "Coin Run",     description = "Collect 30 energy without losing a life", target = 30, reward = 40 },
        new MissionDef { kind = MissionKind.CloseCalls,        id = "clos3",     title = "Close Calls",  description = "Trigger 3 near-misses",                  target = 3,  reward = 50 },
        new MissionDef { kind = MissionKind.ReachDistance,     id = "reach300",  title = "Long Haul",    description = "Reach 300 m in one run",                 target = 300, reward = 60 },
        new MissionDef { kind = MissionKind.ComboKing,         id = "combo5",    title = "Combo King",   description = "Hit a ×5 combo multiplier",               target = 1,  reward = 50 },
        new MissionDef { kind = MissionKind.AirTime,           id = "jump5",     title = "Air Time",     description = "Perform 5 jumps in one run",              target = 5,  reward = 30 },
        new MissionDef { kind = MissionKind.WinWithoutHit,     id = "winNohit",  title = "Unbroken",     description = "Complete a level with 3 lives",           target = 1,  reward = 70 },
        new MissionDef { kind = MissionKind.PerfectRun,        id = "perfect",   title = "Perfect Run",  description = "Win without taking a single hit",         target = 1,  reward = 80 },
    };

    // Active missions for this run (up to 3)
    public readonly List<MissionDef> Active = new List<MissionDef>();
    public readonly List<int> ActiveProgress = new List<int>();

    // Run-level tracking
    int coinsThisRunNoHit;
    int closeCallsThisRun;
    int jumpsThisRun;
    float maxDistanceThisRun;
    int maxComboThisRun;
    bool lostLifeThisRun;

    void Awake()
    {
        Instance = this;
        PickMissionsForRun();
    }

    void OnEnable()
    {
        GameEvents.RunStarted += OnRunStarted;
        GameEvents.EnergyCollected += OnEnergy;
        GameEvents.NearMiss += OnNearMiss;
        GameEvents.LifeLost += OnLifeLost;
        GameEvents.RunWon += OnRunWon;
    }
    void OnDisable()
    {
        GameEvents.RunStarted -= OnRunStarted;
        GameEvents.EnergyCollected -= OnEnergy;
        GameEvents.NearMiss -= OnNearMiss;
        GameEvents.LifeLost -= OnLifeLost;
        GameEvents.RunWon -= OnRunWon;
    }

    void PickMissionsForRun()
    {
        Active.Clear();
        ActiveProgress.Clear();

        // Pick 3 unfinished missions, prefer variety
        int picked = 0;
        foreach (var m in missionPool)
        {
            if (picked >= 3) break;
            if (!IsCompleted(m.id))
            {
                Active.Add(m);
                ActiveProgress.Add(0);
                picked++;
            }
        }
        // If all completed, cycle back — reset and pick first 3
        if (picked < 3)
        {
            foreach (var m in missionPool)
            {
                if (picked >= 3) break;
                if (!Active.Contains(m))
                {
                    Active.Add(m);
                    ActiveProgress.Add(0);
                    picked++;
                }
            }
        }
    }

    void OnRunStarted()
    {
        coinsThisRunNoHit = 0;
        closeCallsThisRun = 0;
        jumpsThisRun = 0;
        maxDistanceThisRun = 0f;
        maxComboThisRun = 0;
        lostLifeThisRun = false;

        PickMissionsForRun();
    }

    void OnEnergy()
    {
        if (!lostLifeThisRun) coinsThisRunNoHit++;
        UpdateProgress();
    }

    void OnNearMiss()
    {
        closeCallsThisRun++;
        UpdateProgress();
    }

    void OnLifeLost(int _)
    {
        lostLifeThisRun = true;
    }

    void OnRunWon()
    {
        // Win-level missions complete on the win event
        UpdateProgress();
    }

    void Update()
    {
        // Distance and combo tracked each frame
        if (ScoreManager.Instance != null && GameManager.Instance != null && GameManager.Instance.IsPlaying)
        {
            maxDistanceThisRun = Mathf.Max(maxDistanceThisRun, ScoreManager.Instance.Distance);
            maxComboThisRun = Mathf.Max(maxComboThisRun, ScoreManager.Instance.Multiplier);
        }

        // Count jumps — approximate by watching for a new jump from PlayerController
        // Instead of hooking into PlayerController, count via tracked y-velocity transitions
        // (simpler — see jump counting in a separate hook, if needed)
        UpdateProgress();
    }

    void UpdateProgress()
    {
        for (int i = 0; i < Active.Count; i++)
        {
            var m = Active[i];
            if (IsCompleted(m.id)) continue;
            int progress = GetProgress(m.kind);
            ActiveProgress[i] = progress;
            if (progress >= m.target && m.target > 0)
            {
                CompleteMission(m);
            }
        }
    }

    int GetProgress(MissionKind kind)
    {
        switch (kind)
        {
            case MissionKind.CollectCoinsNoHit: return coinsThisRunNoHit;
            case MissionKind.CloseCalls: return closeCallsThisRun;
            case MissionKind.ReachDistance: return Mathf.FloorToInt(maxDistanceThisRun);
            case MissionKind.ComboKing: return maxComboThisRun >= 5 ? 1 : 0;
            case MissionKind.AirTime: return jumpsThisRun;
            case MissionKind.WinWithoutHit: return (GameManager.Instance != null && GameManager.Instance.State == GameState.Won && !lostLifeThisRun) ? 1 : 0;
            case MissionKind.PerfectRun: return (GameManager.Instance != null && GameManager.Instance.State == GameState.Won && !lostLifeThisRun) ? 1 : 0;
        }
        return 0;
    }

    void CompleteMission(MissionDef m)
    {
        if (IsCompleted(m.id)) return;
        PlayerPrefs.SetInt("Mission_" + m.id, 1);
        PlayerPrefs.Save();
        HighScoreStorage.AddEnergy(m.reward);

        // Fire a UI event for the popup
        GameEvents.RaiseMissionCompleted(m.title, m.reward);

        Debug.Log($"[Mission complete] {m.title} — +{m.reward} energy");
    }

    public bool IsCompleted(string id)
    {
        return PlayerPrefs.GetInt("Mission_" + id, 0) == 1;
    }

    public void ResetAllMissions()
    {
        foreach (var m in missionPool)
            PlayerPrefs.DeleteKey("Mission_" + m.id);
        PlayerPrefs.Save();
    }

    // Called by PlayerController when a jump is triggered
    public void RecordJump() { jumpsThisRun++; UpdateProgress(); }
}