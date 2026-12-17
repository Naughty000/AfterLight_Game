using UnityEngine;
using System;

public static class HighScoreStorage
{
    const string KeyEasy = "Afterlight.BestDistance_Easy";
    const string KeyMedium = "Afterlight.BestDistance_Medium";
    const string KeyHard = "Afterlight.BestDistance_Hard";
    const string KeyDaily = "Afterlight.BestDistance_Daily";

    const string EnergyKey = "Afterlight.TotalEnergy";
    const string LivesKey = "Afterlight.UpgradeLives";
    const string MagnetKey = "Afterlight.UpgradeMagnet";

    const string DailyDateKey = "Afterlight.DailyDate";
    const string DailyGoalKey = "Afterlight.DailyGoal";
    const string DailyTargetKey = "Afterlight.DailyTarget";
    const string DailyCompletedKey = "Afterlight.DailyCompleted";

    static string GetKey(GameDifficulty level, bool isDaily)
    {
        if (isDaily) return KeyDaily;
        switch (level)
        {
            case GameDifficulty.Easy: return KeyEasy;
            case GameDifficulty.Medium: return KeyMedium;
            case GameDifficulty.Hard: return KeyHard;
            default: return KeyMedium;
        }
    }

    public static float Load(GameDifficulty level, bool isDaily = false) =>
        PlayerPrefs.GetFloat(GetKey(level, isDaily), 0f);

    public static bool TrySave(float distance, GameDifficulty level, bool isDaily = false)
    {
        string key = GetKey(level, isDaily);
        if (distance > PlayerPrefs.GetFloat(key, 0f))
        {
            PlayerPrefs.SetFloat(key, distance);
            PlayerPrefs.Save();
            return true;
        }
        return false;
    }

    public static int LoadTotalEnergy() => PlayerPrefs.GetInt(EnergyKey, 0);
    public static void AddEnergy(int amount) { PlayerPrefs.SetInt(EnergyKey, LoadTotalEnergy() + amount); PlayerPrefs.Save(); }
    public static bool SpendEnergy(int amount)
    {
        int current = LoadTotalEnergy();
        if (current >= amount)
        {
            PlayerPrefs.SetInt(EnergyKey, current - amount);
            PlayerPrefs.Save();
            return true;
        }
        return false;
    }

    public static bool HasExtraLife() => PlayerPrefs.GetInt(LivesKey, 0) == 1;
    public static void BuyExtraLife() { PlayerPrefs.SetInt(LivesKey, 1); PlayerPrefs.Save(); }

    public static bool HasPermanentMagnet() => PlayerPrefs.GetInt(MagnetKey, 0) == 1;
    public static void BuyPermanentMagnet() { PlayerPrefs.SetInt(MagnetKey, 1); PlayerPrefs.Save(); }

    // ---------- Daily Challenge (now seeded by UTC date) ----------

    public static void CheckDailyChallenge()
    {
        string today = DailySeed.TodayString();
        string savedDate = PlayerPrefs.GetString(DailyDateKey, "");

        if (today != savedDate)
        {
            PlayerPrefs.SetString(DailyDateKey, today);

            // Deterministic per-day goal type and target — same for everyone, all day.
            var rng = new System.Random(DailySeed.Today());
            int goalType = rng.Next(0, 3);           // 0 Distance, 1 Energy, 2 Survival
            int target = goalType == 0 ? 400 : goalType == 1 ? 50 : 45;

            PlayerPrefs.SetInt(DailyGoalKey, goalType);
            PlayerPrefs.SetInt(DailyTargetKey, target);
            PlayerPrefs.SetInt(DailyCompletedKey, 0);
            PlayerPrefs.Save();
        }
    }

    public static int GetDailyGoalType() => PlayerPrefs.GetInt(DailyGoalKey, 0);
    public static int GetDailyTarget() => PlayerPrefs.GetInt(DailyTargetKey, 400);
    public static bool IsDailyCompleted() => PlayerPrefs.GetInt(DailyCompletedKey, 0) == 1;

    public static void CompleteDailyChallenge()
    {
        PlayerPrefs.SetInt(DailyCompletedKey, 1);
        AddEnergy(500);
        PlayerPrefs.Save();
    }
}