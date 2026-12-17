using UnityEngine;

[CreateAssetMenu(menuName = "Afterlight/Level", fileName = "Level_")]
public class LevelDefinition : ScriptableObject
{
    [Header("Identity")]
    public int levelIndex = 1;
    public string title = "Streetlights";
    public string biomeName = "City";
    public string subtitle = "The last lights of the city.";

    [Header("Goal")]
    public GoalType goalType = GoalType.Distance;
    public float targetAmount = 300f;

    [Header("Difficulty — overrides global tier (0 = use tier default)")]
    public GameDifficulty difficulty = GameDifficulty.Easy;
    public float baseSpeedOverride = 0f;
    public float maxSpeedOverride = 0f;
    public float spawnIntervalOverride = 0f;
    public float speedRampOverride = 0f;

    [Header("Progression")]
    public int unlockedAfterLevel = 0;

    // Helper for UI: human-readable goal text
    public string GoalText()
    {
        switch (goalType)
        {
            case GoalType.Distance: return "Reach " + Mathf.FloorToInt(targetAmount) + " m";
            case GoalType.Energy: return "Collect " + Mathf.FloorToInt(targetAmount) + " energy";
            case GoalType.Survival: return "Survive " + Mathf.FloorToInt(targetAmount) + " s";
        }
        return "";
    }

    // Helper for UI: 1-3 stars based on difficulty tier
    public int DifficultyStars()
    {
        switch (difficulty)
        {
            case GameDifficulty.Easy: return 1;
            case GameDifficulty.Medium: return 2;
            case GameDifficulty.Hard: return 3;
        }
        return 1;
    }
}