using System.Collections.Generic;
using UnityEngine;

public class PowerUpController : MonoBehaviour
{
    public static PowerUpController Instance { get; private set; }

    [Header("Fallback Durations (used only when no PowerUpData asset exists)")]
    [Tooltip("Shield duration in seconds if no Shield PowerUpData asset is found.")]
    [Range(1f, 30f)] public float shieldDuration = 10f;

    [Tooltip("Magnet duration in seconds if no Magnet PowerUpData asset is found.")]
    [Range(1f, 30f)] public float magnetDuration = 8f;

    [Tooltip("Slow-Time duration in seconds if no SlowTime PowerUpData asset is found.")]
    [Range(1f, 30f)] public float slowDuration = 5f;

    readonly Dictionary<PowerUpType, float> timers = new Dictionary<PowerUpType, float>();
    PowerUpData[] powerUpDefs;

    void Awake()
    {
        Instance = this;
        powerUpDefs = Resources.LoadAll<PowerUpData>("PowerUps");
    }

    void OnEnable() { GameEvents.RunStarted += ResetRun; }
    void OnDisable() { GameEvents.RunStarted -= ResetRun; }

    void ResetRun()
    {
        timers.Clear();
        if (DifficultyManager.Instance != null) DifficultyManager.Instance.SetSlowTime(false);

        if (HighScoreStorage.HasPermanentMagnet())
        {
            Activate(PowerUpType.Magnet);
        }
    }

    public bool IsActive(PowerUpType t) { return timers.ContainsKey(t); }
    public float Remaining(PowerUpType t) { return timers.ContainsKey(t) ? timers[t] : 0f; }

    float DurationOf(PowerUpType t)
    {
        if (powerUpDefs != null)
            foreach (var p in powerUpDefs)
                if (p != null && p.type == t) return p.duration;

        if (t == PowerUpType.Shield) return shieldDuration;
        if (t == PowerUpType.Magnet) return magnetDuration;
        return slowDuration;
    }

    public void Activate(PowerUpType t)
    {
        float d = DurationOf(t);
        timers[t] = d;
        if (t == PowerUpType.SlowTime) DifficultyManager.Instance.SetSlowTime(true);
        GameEvents.RaisePowerUpActivated(t, d);
    }

    public bool TryAbsorbHit()
    {
        if (!IsActive(PowerUpType.Shield)) return false;
        Expire(PowerUpType.Shield);
        return true;
    }

    void Expire(PowerUpType t)
    {
        timers.Remove(t);
        if (t == PowerUpType.SlowTime) DifficultyManager.Instance.SetSlowTime(false);
        GameEvents.RaisePowerUpExpired(t);
    }

    void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;
        var keys = new List<PowerUpType>(timers.Keys);
        foreach (var k in keys)
        {
            timers[k] -= Time.deltaTime;
            if (timers[k] <= 0f) Expire(k);
        }
    }
}