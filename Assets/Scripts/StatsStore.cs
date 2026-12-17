using System.Collections.Generic;
using UnityEngine;

// Lecture 7/8b: static store. PlayerPrefs stores the serialized JSON string.
// Lecture 13 §4: playtest logging via firstHitTime + runDuration.
public static class StatsStore
{
    const string Key = "Afterlight.RunStats";

    public static RunStats Load()
    {
        if (!PlayerPrefs.HasKey(Key)) return new RunStats();
        return JsonUtility.FromJson<RunStats>(PlayerPrefs.GetString(Key)) ?? new RunStats();
    }

    public static void Save(RunStats s)
    {
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(s));
        PlayerPrefs.Save();
    }

    // Convenience: record one finished run and persist.
    public static RunStats RecordRun(float distance, int energy, bool newBest,
                                     List<string> hitKinds, float firstHitTime, float runDuration)
    {
        var s = Load();
        s.totalRuns++;
        s.totalDistance += distance;
        s.totalEnergyCollected += energy;
        if (newBest) s.bestDistance = distance;
        if (energy > s.bestEnergy) s.bestEnergy = energy;

        // Playtest metrics — most recent run
        s.firstHitTime = firstHitTime;
        s.runDuration = runDuration;
        if (runDuration > s.longestSurvival) s.longestSurvival = runDuration;

        if (hitKinds != null)
            foreach (var k in hitKinds) s.AddHit(k);

        Save(s);
        return s;
    }

    // Convenience overload for callers that don't have timing data.
    public static RunStats RecordRun(float distance, int energy, bool newBest, List<string> hitKinds)
    {
        return RecordRun(distance, energy, newBest, hitKinds, -1f, 0f);
    }
}