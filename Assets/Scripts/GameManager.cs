using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public GameState State { get; private set; } = GameState.MainMenu;
    public bool IsPlaying => State == GameState.Playing;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        Time.timeScale = 0f;
        Options.Apply();

        // Phase 1B: start with biome 1 active so the menu has a valid backdrop
        if (BiomeManager.Instance != null)
            BiomeManager.Instance.SetForLevel(1);
    }

    void OnEnable()
    {
        GameEvents.RunEnded += OnRunEnded;
        GameEvents.RunWon += OnRunWon;
    }
    void OnDisable()
    {
        GameEvents.RunEnded -= OnRunEnded;
        GameEvents.RunWon -= OnRunWon;
    }

    void Start() { SetState(GameState.MainMenu); }

    void Update()
    {
        bool pausePressed = Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P);
        switch (State)
        {
            case GameState.MainMenu:
            case GameState.GameOver:
            case GameState.Won:
                if (Input.GetKeyDown(KeyCode.Return)) StartRun();
                break;
            case GameState.Playing:
                if (pausePressed) Pause();
                break;
            case GameState.Paused:
                if (pausePressed) Resume();
                break;
        }
    }

    public void StartRun()
    {
        GameEvents.RaiseRunStarted();
        SetState(GameState.Playing);
    }

    public void Pause() { if (State == GameState.Playing) SetState(GameState.Paused); }
    public void Resume() { if (State == GameState.Paused) SetState(GameState.Playing); }
    public void Restart() { StartRun(); }
    public void GoToMenu() { SetState(GameState.MainMenu); }

    void OnRunEnded()
    {
        ScoreManager.Instance.FinalizeRun();
        SetState(GameState.GameOver);
    }

    void OnRunWon()
    {
        if (State != GameState.Playing) return;

        // Phase 1B: completing a level unlocks the next one
        if (LevelManager.Instance != null)
            LevelManager.Instance.MarkLevelCompleted(LevelManager.Instance.CurrentLevelIndex);

        ScoreManager.Instance.FinalizeRun();
        SetState(GameState.Won);
    }

    void SetState(GameState s)
    {
        State = s;
        Time.timeScale = (s == GameState.Playing) ? 1f : 0f;
        GameEvents.RaiseStateChanged(s);
    }
}