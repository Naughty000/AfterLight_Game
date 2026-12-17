using System;
using System.Collections.Generic;

// Lecture 6/8b: run statistics, persisted as JSON.
// Lecture 13 §4: playtest logging — extends with firstHitTime + runDuration.
[Serializable]
public class RunStats
{
    public int totalRuns;
    public float bestDistance;
    public int bestEnergy;
    public float totalDistance;
    public int totalEnergyCollected;

    // Lecture 13 §4 — playtest instrumentation
    public float firstHitTime;          // seconds until the player's first hit in this run
    public float runDuration;           // total seconds of the most recent run
    public float longestSurvival;       // best runDuration so far

    // Per-kind hit counts (Dictionary<string,int> flattened — JsonUtility can't serialize Dictionary)
    public List<string> kindKeys = new List<string>();
    public List<int> kindCounts = new List<int>();

    public void AddHit(string kind)
    {
        int i = kindKeys.IndexOf(kind);
        if (i < 0) { kindKeys.Add(kind); kindCounts.Add(1); }
        else kindCounts[i]++;
    }

    public int HitsOf(string kind)
    {
        int i = kindKeys.IndexOf(kind);
        return i < 0 ? 0 : kindCounts[i];
    }

    public int TotalHits
    {
        get
        {
            int t = 0;
            foreach (var c in kindCounts) t += c;
            return t;
        }
    }
}