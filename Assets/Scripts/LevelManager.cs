using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    LevelDefinition[] levels;
    public int CurrentLevelIndex { get; private set; } = 1;
    public int MaxLevel => levels != null ? levels.Length : 0;

    // NEW: selected level for the level-select UI (not yet started)
    public int SelectedLevelIndex { get; private set; } = 1;

    void Awake()
    {
        Instance = this;
        levels = Resources.LoadAll<LevelDefinition>("Levels");
        System.Array.Sort(levels, (a, b) => a.levelIndex.CompareTo(b.levelIndex));
    }

    public LevelDefinition GetLevel(int index)
    {
        if (levels == null) return null;
        foreach (var l in levels) if (l.levelIndex == index) return l;
        return null;
    }

    public bool IsLevelCompleted(int index) => PlayerPrefs.GetInt("LevelCompleted_" + index, 0) == 1;

    public bool IsLevelUnlocked(int index)
    {
        var lvl = GetLevel(index);
        if (lvl == null) return false;
        if (lvl.unlockedAfterLevel == 0) return true;
        return IsLevelCompleted(lvl.unlockedAfterLevel);
    }

    public void MarkLevelCompleted(int index)
    {
        PlayerPrefs.SetInt("LevelCompleted_" + index, 1);
        PlayerPrefs.Save();
    }

    public void SelectLevel(int index)
    {
        if (IsLevelUnlocked(index)) SelectedLevelIndex = index;
    }

    public void StartSelected()
    {
        StartLevel(SelectedLevelIndex);
    }

    public void StartLevel(int index)
    {
        var lvl = GetLevel(index);
        if (lvl == null) return;

        CurrentLevelIndex = index;
        GameEvents.RaiseLevelSelected(lvl.difficulty);

        if (DifficultyManager.Instance != null)
        {
            DifficultyManager.Instance.ApplyLevelOverrides(
                lvl.baseSpeedOverride,
                lvl.maxSpeedOverride,
                lvl.spawnIntervalOverride,
                lvl.speedRampOverride);
            DifficultyManager.Instance.SetGoal(lvl.goalType, lvl.targetAmount);
        }

        if (BiomeManager.Instance != null)
            BiomeManager.Instance.SetForLevel(index);

        GameManager.Instance.StartRun();
    }
}