using System;

public enum GameState { MainMenu, Playing, Paused, GameOver, Won }
public enum PowerUpType { Shield, Magnet, SlowTime }
public enum GameDifficulty { Easy, Medium, Hard }

public static class GameEvents
{
    public static event Action RunStarted;
    public static event Action RunEnded;
    public static event Action RunWon;
    public static event Action EnergyCollected;
    public static event Action<int> LifeLost;
    public static event Action<PowerUpType, float> PowerUpActivated;
    public static event Action<PowerUpType> PowerUpExpired;
    public static event Action<GameState> StateChanged;
    public static event Action<GameDifficulty> LevelSelected;
    public static event Action NearMiss;

    // NEW — Improvement 4: Missions
    public static event Action<string, int> MissionCompleted;   // title, reward

    public static void RaiseRunStarted() { RunStarted?.Invoke(); }
    public static void RaiseRunEnded() { RunEnded?.Invoke(); }
    public static void RaiseRunWon() { RunWon?.Invoke(); }
    public static void RaiseEnergyCollected() { EnergyCollected?.Invoke(); }
    public static void RaiseLifeLost(int livesLeft) { LifeLost?.Invoke(livesLeft); }
    public static void RaisePowerUpActivated(PowerUpType t, float d) { PowerUpActivated?.Invoke(t, d); }
    public static void RaisePowerUpExpired(PowerUpType t) { PowerUpExpired?.Invoke(t); }
    public static void RaiseStateChanged(GameState s) { StateChanged?.Invoke(s); }
    public static void RaiseLevelSelected(GameDifficulty d) { LevelSelected?.Invoke(d); }
    public static void RaiseNearMiss() { NearMiss?.Invoke(); }

    // NEW — Improvement 4: Missions
    public static void RaiseMissionCompleted(string title, int reward) { MissionCompleted?.Invoke(title, reward); }
}