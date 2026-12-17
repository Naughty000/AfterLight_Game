using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static bool MainMenuVisible
    {
        get
        {
            if (GameManager.Instance == null) return false;
            return GameManager.Instance.State == GameState.MainMenu;
        }
    }
    Font font;
    GameObject menuPanel, levelMenuPanel, hudGroup, pausePanel, overPanel, winPanel, shopPanel, settingsPanel;
    GameObject missionHudGroup;
    Text energyText, livesText, distText, powerText, bestText, overText, winText;
    Text levelHudText, goalText, comboText;
    Text shopBankText;
    Text nearMissText; float nearMissTimer = 0f;
    Text countdownText;

    Text[] missionHudLines = new Text[3];
    GameObject shopContent;

    void Awake()
    {
        font = Font.CreateDynamicFontFromOSFont("Arial", 28);
        Build();
    }

    void OnEnable()
    {
        GameEvents.StateChanged += OnState;
        GameEvents.EnergyCollected += RefreshCounters;
        GameEvents.RunStarted += RefreshCounters;
        GameEvents.LifeLost += OnLifeLost;
        GameEvents.NearMiss += OnNearMiss;
        GameEvents.MissionCompleted += OnMissionCompleted;
    }
    void OnDisable()
    {
        GameEvents.StateChanged -= OnState;
        GameEvents.EnergyCollected -= RefreshCounters;
        GameEvents.RunStarted -= RefreshCounters;
        GameEvents.LifeLost -= OnLifeLost;
        GameEvents.NearMiss -= OnNearMiss;
        GameEvents.MissionCompleted -= OnMissionCompleted;
    }

    void OnLifeLost(int livesLeft) { RefreshCounters(); }

    void OnNearMiss()
    {
        if (nearMissText != null) { nearMissText.text = "CLOSE CALL! +5"; nearMissTimer = 1f; }
    }

    void OnMissionCompleted(string title, int reward)
    {
        if (nearMissText != null)
        {
            nearMissText.text = $"★ {title} — +{reward} energy";
            nearMissText.color = new Color(1f, 0.9f, 0.3f, 1f);
            nearMissTimer = 2f;
        }
    }

    void OnState(GameState s)
    {
        StopAllCoroutines();
        if (countdownText != null) countdownText.text = "";

        menuPanel.SetActive(s == GameState.MainMenu);
        if (levelMenuPanel != null) levelMenuPanel.SetActive(false);
        hudGroup.SetActive(s == GameState.Playing || s == GameState.Paused);
        pausePanel.SetActive(s == GameState.Paused);
        overPanel.SetActive(s == GameState.GameOver);
        winPanel.SetActive(s == GameState.Won);
        if (shopPanel != null) shopPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (missionHudGroup != null) missionHudGroup.SetActive(s == GameState.Playing || s == GameState.Paused);

        if (s == GameState.GameOver) ShowResults();
        if (s == GameState.Won) ShowWinResults();
        RefreshCounters();

        if (s == GameState.MainMenu)
        {
            bestText.text = "<color=#88ccff>Easy</color>    " + Mathf.FloorToInt(HighScoreStorage.Load(GameDifficulty.Easy)) + " m"
                          + "\n<color=#ffcc66>Medium</color>    " + Mathf.FloorToInt(HighScoreStorage.Load(GameDifficulty.Medium)) + " m"
                          + "\n<color=#ff7777>Hard</color>    " + Mathf.FloorToInt(HighScoreStorage.Load(GameDifficulty.Hard)) + " m";
        }
        if (s == GameState.Playing) StartCoroutine(StartCountdown());
    }

    IEnumerator StartCountdown()
    {
        Time.timeScale = 0f;
        if (countdownText != null)
        {
            countdownText.text = "3"; yield return new WaitForSecondsRealtime(0.6f);
            countdownText.text = "2"; yield return new WaitForSecondsRealtime(0.6f);
            countdownText.text = "1"; yield return new WaitForSecondsRealtime(0.6f);
            countdownText.text = "GO!"; yield return new WaitForSecondsRealtime(0.4f);
            countdownText.text = "";
        }
        Time.timeScale = 1f;
    }

    void RefreshCounters()
    {
        if (ScoreManager.Instance == null || PlayerHealth.Instance == null) return;
        energyText.text = "Energy: " + ScoreManager.Instance.Energy;
        livesText.text = "Lives: " + PlayerHealth.Instance.Lives;
    }

    void Update()
    {
        UpdateMissionHud();

        if (!hudGroup.activeSelf || ScoreManager.Instance == null) return;
        var diff = DifficultyManager.Instance;
        var score = ScoreManager.Instance;

        distText.text = Mathf.FloorToInt(score.Distance) + " m";
        if (levelHudText != null)
        {
            if (score.IsDailyChallenge)
                levelHudText.text = "DAILY CHALLENGE";
            else if (LevelManager.Instance != null)
            {
                var lvl = LevelManager.Instance.GetLevel(LevelManager.Instance.CurrentLevelIndex);
                levelHudText.text = lvl != null ? $"Level {lvl.levelIndex} — {lvl.title}" : "Level";
            }
            else
                levelHudText.text = "Level: " + diff.CurrentLevel.ToString();
        }

        if (diff.CurrentGoalType == GoalType.Distance)
        {
            goalText.text = "Goal: Reach " + Mathf.FloorToInt(diff.TargetGoalAmount) + " m";
            goalText.color = (score.Distance > diff.TargetGoalAmount * 0.8f) ? Color.green : Color.white;
        }
        else if (diff.CurrentGoalType == GoalType.Energy)
        {
            goalText.text = "Goal: Collect " + Mathf.FloorToInt(diff.TargetGoalAmount) + " Energy";
            goalText.color = (score.Energy > diff.TargetGoalAmount * 0.8f) ? Color.green : Color.white;
        }
        else if (diff.CurrentGoalType == GoalType.Survival)
        {
            float timeLeft = Mathf.Max(0, diff.TargetGoalAmount - diff.Elapsed);
            goalText.text = "Goal: Survive " + Mathf.CeilToInt(timeLeft) + "s";
            goalText.color = (timeLeft < 10f) ? Color.green : Color.white;
        }

        if (score.Multiplier > 1)
        {
            comboText.text = "COMBO x" + score.Multiplier;
            comboText.transform.localScale = Vector3.one * (1f + Mathf.Sin(Time.time * 10f) * 0.1f);
        }
        else
        {
            comboText.text = "";
            comboText.transform.localScale = Vector3.one;
        }

        if (nearMissTimer > 0f)
        {
            nearMissTimer -= Time.deltaTime;
            Color c = nearMissText.color;
            c.a = nearMissTimer;
            nearMissText.color = c;
        }
        else if (nearMissText != null && nearMissText.text != "") nearMissText.text = "";

        var pc = PowerUpController.Instance;
        var sb = new StringBuilder();
        foreach (PowerUpType t in System.Enum.GetValues(typeof(PowerUpType)))
            if (pc.IsActive(t)) sb.Append(t).Append(' ').Append(Mathf.CeilToInt(pc.Remaining(t))).Append("s    ");
        powerText.text = sb.ToString();
    }

    void UpdateMissionHud()
    {
        if (missionHudGroup == null || Missions.Instance == null) return;

        bool show = GameManager.Instance != null && GameManager.Instance.IsPlaying;
        if (missionHudGroup.activeSelf != show) missionHudGroup.SetActive(show);
        if (!show) return;

        var active = Missions.Instance.Active;
        var progress = Missions.Instance.ActiveProgress;

        for (int i = 0; i < missionHudLines.Length; i++)
        {
            if (i < active.Count)
            {
                var m = active[i];
                int prog = i < progress.Count ? progress[i] : 0;
                missionHudLines[i].text = $"• {m.title}: {prog}/{m.target}  (+{m.reward} ⚡)";
            }
            else
            {
                missionHudLines[i].text = "";
            }
        }
    }

    void ShowResults()
    {
        var s = ScoreManager.Instance;
        overText.text = "GAME OVER\n\nDistance: " + Mathf.FloorToInt(s.Distance) + " m"
                      + "\nEnergy collected: " + s.Energy
                      + "\nBest (" + DifficultyManager.Instance.CurrentLevel + "): " + Mathf.FloorToInt(s.BestDistance) + " m"
                      + (s.NewBest ? "\n\n<color=#ffdd44>NEW BEST!</color>" : "");
    }

    void ShowWinResults()
    {
        var s = ScoreManager.Instance;
        var diff = DifficultyManager.Instance;

        if (s.IsDailyChallenge)
        {
            if (!HighScoreStorage.IsDailyCompleted())
            {
                HighScoreStorage.CompleteDailyChallenge();
                winText.text = "DAILY CHALLENGE COMPLETE!\n\n<color=#ffdd44>You earned 500 Energy!</color>";
            }
            else winText.text = "DAILY CHALLENGE COMPLETE!\n\nToday's reward is already claimed.";
            return;
        }

        string goalAchieved = "";
        if (diff.CurrentGoalType == GoalType.Distance) goalAchieved = "You reached " + Mathf.FloorToInt(diff.TargetGoalAmount) + "m!";
        else if (diff.CurrentGoalType == GoalType.Energy) goalAchieved = "You collected " + Mathf.FloorToInt(diff.TargetGoalAmount) + " Energy!";
        else if (diff.CurrentGoalType == GoalType.Survival) goalAchieved = "You survived for " + Mathf.FloorToInt(diff.TargetGoalAmount) + " seconds!";

        winText.text = "LEVEL COMPLETE!\n\n" + goalAchieved
                     + "\n\nTotal Distance: " + Mathf.FloorToInt(s.Distance) + " m"
                     + "\nTotal Energy: " + s.Energy;
    }

    // ============================================================
    //  BUILD
    // ============================================================
    void Build()
    {
        if (FindEventSystem() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        var canvasGO = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;
        Transform root = canvasGO.transform;

        // HUD
        hudGroup = Group(root, "HUD");
        energyText = Label(hudGroup.transform, "Energy: 0", 32, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(24, -20), new Vector2(400, 50));
        livesText = Label(hudGroup.transform, "Lives: 3", 32, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(24, -64), new Vector2(400, 50));
        distText = Label(hudGroup.transform, "0 m", 40, TextAnchor.UpperRight, new Vector2(1, 1), new Vector2(-24, -20), new Vector2(400, 60));
        levelHudText = Label(hudGroup.transform, "Level", 28, TextAnchor.UpperRight, new Vector2(1, 1), new Vector2(-24, -80), new Vector2(400, 50));
        goalText = Label(hudGroup.transform, "Goal: ...", 32, TextAnchor.UpperRight, new Vector2(1, 1), new Vector2(-24, -130), new Vector2(400, 50));
        comboText = Label(hudGroup.transform, "", 40, TextAnchor.MiddleCenter, new Vector2(0.5f, 1f), new Vector2(0, -80), new Vector2(400, 60));
        comboText.color = Color.yellow;
        nearMissText = Label(hudGroup.transform, "", 45, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0, 100), new Vector2(600, 80));
        nearMissText.color = Color.cyan;
        nearMissText.supportRichText = true;
        nearMissText.gameObject.AddComponent<UITextPop>();
        countdownText = Label(hudGroup.transform, "", 120, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(800, 200));
        countdownText.color = Color.white;
        countdownText.gameObject.AddComponent<UITextPop>();
        powerText = Label(hudGroup.transform, "", 28, TextAnchor.LowerCenter, new Vector2(0.5f, 0), new Vector2(0, 20), new Vector2(900, 50));
        MakeStyledButton(hudGroup.transform, "Pause", new Vector2(0, -50), new Vector2(140, 44), 20,
                         new Color(0.30f, 0.42f, 0.55f, 0.95f), Color.white).GetComponent<Button>().onClick.AddListener(() => GameManager.Instance.Pause());

        // Mission HUD
        missionHudGroup = Group(root, "MissionHud");
        for (int i = 0; i < missionHudLines.Length; i++)
        {
            missionHudLines[i] = Label(missionHudGroup.transform, "", 20, TextAnchor.LowerLeft,
                new Vector2(0, 0), new Vector2(20, 70 + i * 24), new Vector2(500, 24));
            missionHudLines[i].color = new Color(0.75f, 0.85f, 1f, 0.9f);
        }
        missionHudGroup.SetActive(false);

        // Main menu
        menuPanel = Panel(root, "MainMenu", new Color(0f, 0f, 0.05f, 0.72f));
        BuildMainMenu(menuPanel.transform);

        // Level select
        levelMenuPanel = Panel(root, "LevelMenu", new Color(0f, 0f, 0.05f, 0.92f));

        // Shop
        BuildShopPanel(root);

        // Settings
        settingsPanel = Panel(root, "Settings", new Color(0f, 0.05f, 0.1f, 0.95f));
        Label(settingsPanel.transform, "SETTINGS", 70, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0, 200), new Vector2(800, 100));
        MakeToggle(settingsPanel.transform, "Mute", new Vector2(0.5f, 0.5f), new Vector2(0, 80), Options.Muted, v => { Options.Muted = v; });
        MakeToggle(settingsPanel.transform, "Reduced Screen Shake", new Vector2(0.5f, 0.5f), new Vector2(0, 0), Options.ReducedShake, v => { Options.ReducedShake = v; });
        MakeSlider(settingsPanel.transform, "Volume", new Vector2(0.5f, 0.5f), new Vector2(0, -90), 0f, 1f, Options.MasterVolume, v => { Options.MasterVolume = v; });
        MakeButton(settingsPanel.transform, "BACK", new Vector2(0.5f, 0.5f), new Vector2(0, -200), new Vector2(200, 70), 28, () => { settingsPanel.SetActive(false); menuPanel.SetActive(true); });

        // Pause / Over / Win
        pausePanel = Panel(root, "Pause", new Color(0f, 0f, 0f, 0.6f));
        Label(pausePanel.transform, "PAUSED", 70, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0, 120), new Vector2(800, 100));
        MakeButton(pausePanel.transform, "Resume", new Vector2(0.5f, 0.5f), new Vector2(0, 20), new Vector2(320, 70), 32, () => GameManager.Instance.Resume());
        MakeButton(pausePanel.transform, "Main Menu", new Vector2(0.5f, 0.5f), new Vector2(0, -70), new Vector2(320, 70), 32, () => GameManager.Instance.GoToMenu());

        overPanel = Panel(root, "GameOver", new Color(0.05f, 0f, 0f, 0.8f));
        overText = Label(overPanel.transform, "", 44, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0, 70), new Vector2(900, 400));
        overText.supportRichText = true;
        MakeButton(overPanel.transform, "Main Menu", new Vector2(0.5f, 0.5f), new Vector2(0, -190), new Vector2(320, 70), 32, () => GameManager.Instance.GoToMenu());

        winPanel = Panel(root, "WinScreen", new Color(0f, 0.2f, 0f, 0.85f));
        winText = Label(winPanel.transform, "", 50, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0, 50), new Vector2(900, 400));
        winText.supportRichText = true;
        MakeButton(winPanel.transform, "Main Menu", new Vector2(0.5f, 0.5f), new Vector2(0, -190), new Vector2(320, 70), 32, () => GameManager.Instance.GoToMenu());
    }

    void BuildMainMenu(Transform parent)
    {
        var title = Label(parent, "AFTERLIGHT", 78, TextAnchor.MiddleCenter,
                          new Vector2(0.5f, 0.5f), new Vector2(0, 230), new Vector2(1000, 100));
        title.fontStyle = FontStyle.Bold;
        title.color = new Color(0.95f, 0.98f, 1f);
        title.gameObject.AddComponent<UIPulse>();

        Label(parent, "a neon survival run", 22, TextAnchor.MiddleCenter,
              new Vector2(0.5f, 0.5f), new Vector2(0, 160), new Vector2(600, 36))
              .color = new Color(0.55f, 0.85f, 1f, 0.85f);

        var playBtn = MakeStyledButton(parent, "▶  PLAY", new Vector2(0, 60), new Vector2(360, 80), 40,
                                       new Color(0.15f, 0.65f, 0.35f, 1f), Color.white);
        playBtn.GetComponent<Button>().onClick.AddListener(() =>
        {
            levelMenuPanel.SetActive(true);
            menuPanel.SetActive(false);
            RefreshLevelMenu();
        });

        var dailyBtn = MakeStyledButton(parent, "DAILY CHALLENGE", new Vector2(-215, -50), new Vector2(210, 56), 18,
                                        new Color(0.55f, 0.30f, 0.75f, 1f), Color.white);
        dailyBtn.GetComponent<Button>().onClick.AddListener(() =>
        {
            HighScoreStorage.CheckDailyChallenge();
            DifficultyManager.Instance.SetDailyChallenge(HighScoreStorage.GetDailyGoalType(), HighScoreStorage.GetDailyTarget());
            ScoreManager.Instance.SetDailyChallengeMode();
            GameManager.Instance.StartRun();
        });

        var shopBtn = MakeStyledButton(parent, "SHOP", new Vector2(0, -50), new Vector2(160, 56), 22,
                                       new Color(0.85f, 0.55f, 0.15f, 1f), Color.white);
        shopBtn.GetComponent<Button>().onClick.AddListener(() =>
        {
            shopPanel.SetActive(true);
            menuPanel.SetActive(false);
            RefreshShop();
        });

        var settingsBtn = MakeStyledButton(parent, "SETTINGS", new Vector2(215, -50), new Vector2(210, 56), 18,
                                           new Color(0.30f, 0.40f, 0.55f, 1f), Color.white);
        settingsBtn.GetComponent<Button>().onClick.AddListener(() =>
        {
            settingsPanel.SetActive(true);
            menuPanel.SetActive(false);
        });

        bestText = Label(parent, "", 24, TextAnchor.MiddleCenter,
                         new Vector2(0.5f, 0.5f), new Vector2(0, -170), new Vector2(500, 110));
        bestText.supportRichText = true;
        bestText.lineSpacing = 1.2f;

        Label(parent, "Press  ENTER  to play the last level  ·  ESC  to pause", 15, TextAnchor.MiddleCenter,
              new Vector2(0.5f, 0.5f), new Vector2(0, -300), new Vector2(1000, 24))
              .color = new Color(0.7f, 0.75f, 0.85f, 0.55f);

        // STORY COMPLETE badge — sits on the main menu, only after beating Level 5
        if (PlayerPrefs.GetInt("StoryComplete", 0) == 1)
        {
            var badge = Label(parent, "★ STORY COMPLETE ★", 22, TextAnchor.MiddleCenter,
                              new Vector2(0.5f, 0.5f), new Vector2(0, -360), new Vector2(600, 36));
            badge.color = new Color(1f, 0.9f, 0.4f, 0.85f);
            badge.fontStyle = FontStyle.Bold;
        }
    }

    void BuildShopPanel(Transform root)
    {
        shopPanel = Panel(root, "Shop", new Color(0f, 0.05f, 0.1f, 0.95f));

        Label(shopPanel.transform, "SHOP", 60, TextAnchor.MiddleCenter,
              new Vector2(0.5f, 0.5f), new Vector2(0, 300), new Vector2(800, 80));
        shopBankText = Label(shopPanel.transform, "Bank: 0 Energy", 32, TextAnchor.MiddleCenter,
                             new Vector2(0.5f, 0.5f), new Vector2(0, 250), new Vector2(800, 50));
        shopBankText.color = new Color(1f, 0.85f, 0.3f);

        shopContent = new GameObject("ShopContent", typeof(RectTransform));
        shopContent.transform.SetParent(shopPanel.transform, false);
        var cr = shopContent.GetComponent<RectTransform>();
        cr.anchorMin = new Vector2(0.5f, 0.5f);
        cr.anchorMax = new Vector2(0.5f, 0.5f);
        cr.pivot = new Vector2(0.5f, 0.5f);
        cr.anchoredPosition = Vector2.zero;
        cr.sizeDelta = new Vector2(1280, 500);

        MakeButton(shopPanel.transform, "BACK", new Vector2(0.5f, 0.5f), new Vector2(0, -330),
                   new Vector2(200, 60), 26, () =>
                   {
                       shopPanel.SetActive(false);
                       menuPanel.SetActive(true);
                   });
    }

    void RefreshShop()
    {
        if (shopContent == null) return;
        if (Outfits.Instance == null)
        {
            Debug.LogError("[Shop] Outfits.Instance is NULL — add Outfits component to Bootstrap");
            return;
        }

        foreach (Transform c in shopContent.transform) Destroy(c.gameObject);

        if (shopBankText != null)
            shopBankText.text = "Bank: " + HighScoreStorage.LoadTotalEnergy() + " Energy";

        var outfits = Outfits.Instance;

        AddShopSectionTitle(shopContent.transform, "OUTFITS", new Vector2(0, 200));
        for (int i = 0; i < outfits.outfitPool.Length; i++)
        {
            var o = outfits.outfitPool[i];
            float x = -450f + i * 180f;
            float y = 130f;

            bool owned = outfits.IsOutfitOwned(o.id);
            bool equipped = outfits.EquippedOutfit == o.id;

            string label = $"{o.name}\n{(equipped ? "EQUIPPED" : owned ? "EQUIP" : o.cost + " ⚡")}";

            var btn = MakeStyledButton(shopContent.transform, label,
                                       new Vector2(x, y), new Vector2(160, 90), 16,
                                       equipped ? o.bodyColor : o.bodyColor * 0.7f, Color.white);
            string capturedId = o.id;
            btn.GetComponent<Button>().onClick.AddListener(() =>
            {
                if (outfits.IsOutfitOwned(capturedId)) outfits.EquipOutfit(capturedId);
                else if (outfits.BuyOutfit(capturedId)) outfits.EquipOutfit(capturedId);
                RefreshShop();
            });
        }

        AddShopSectionTitle(shopContent.transform, "HATS", new Vector2(0, 30));
        for (int i = 0; i < outfits.hatPool.Length; i++)
        {
            var h = outfits.hatPool[i];
            float x = -450f + i * 180f;
            float y = -40f;

            bool owned = outfits.IsHatOwned(h.id);
            bool equipped = outfits.EquippedHat == h.id;

            string label = $"{h.name}\n{(equipped ? "EQUIPPED" : owned ? "EQUIP" : h.cost + " ⚡")}";

            Color btnCol = h.id == "none" ? new Color(0.30f, 0.40f, 0.55f, 1f) : h.color * 0.7f;

            var btn = MakeStyledButton(shopContent.transform, label,
                                       new Vector2(x, y), new Vector2(160, 90), 16,
                                       equipped ? Color.Lerp(btnCol, Color.white, 0.25f) : btnCol, Color.white);
            string capturedId = h.id;
            btn.GetComponent<Button>().onClick.AddListener(() =>
            {
                if (outfits.IsHatOwned(capturedId)) outfits.EquipHat(capturedId);
                else if (outfits.BuyHat(capturedId)) outfits.EquipHat(capturedId);
                RefreshShop();
            });
        }

        AddShopSectionTitle(shopContent.transform, "TRAILS", new Vector2(0, -140));
        for (int i = 0; i < outfits.trailPool.Length; i++)
        {
            var t = outfits.trailPool[i];
            float x = -450f + i * 180f;
            float y = -210f;

            bool owned = outfits.IsTrailOwned(t.id);
            bool equipped = outfits.EquippedTrail == t.id;

            string label = $"{t.name}\n{(equipped ? "EQUIPPED" : owned ? "EQUIP" : t.cost + " ⚡")}";

            var btn = MakeStyledButton(shopContent.transform, label,
                                       new Vector2(x, y), new Vector2(160, 90), 16,
                                       equipped ? t.color : t.color * 0.65f, Color.white);
            string capturedId = t.id;
            btn.GetComponent<Button>().onClick.AddListener(() =>
            {
                if (outfits.IsTrailOwned(capturedId)) outfits.EquipTrail(capturedId);
                else if (outfits.BuyTrail(capturedId)) outfits.EquipTrail(capturedId);
                RefreshShop();
            });
        }
    }

    void AddShopSectionTitle(Transform parent, string text, Vector2 pos)
    {
        var t = Label(parent, "— " + text + " —", 22, TextAnchor.MiddleCenter,
                      new Vector2(0.5f, 0.5f), pos, new Vector2(600, 30));
        t.color = new Color(0.55f, 0.85f, 1f, 0.9f);
    }

    void RefreshLevelMenu()
    {
        if (levelMenuPanel == null || LevelManager.Instance == null) return;

        foreach (Transform c in levelMenuPanel.transform) Destroy(c.gameObject);

        Label(levelMenuPanel.transform, "CHOOSE YOUR RUN", 56, TextAnchor.MiddleCenter,
              new Vector2(0.5f, 0.5f), new Vector2(0, 280), new Vector2(1000, 80));

        int n = LevelManager.Instance.MaxLevel;
        int selected = LevelManager.Instance.SelectedLevelIndex;

        if (!LevelManager.Instance.IsLevelUnlocked(selected))
        {
            selected = 1;
            LevelManager.Instance.SelectLevel(1);
        }

        for (int i = 1; i <= n; i++)
        {
            var lvl = LevelManager.Instance.GetLevel(i);
            if (lvl == null) continue;

            bool unlocked = LevelManager.Instance.IsLevelUnlocked(i);
            bool completed = LevelManager.Instance.IsLevelCompleted(i);
            bool isSelected = (i == selected);

            float x = -320f + (i - 1) * 160f;
            float y = 60f;

            var card = new GameObject("Card_" + i, typeof(RectTransform), typeof(Image), typeof(Button));
            card.transform.SetParent(levelMenuPanel.transform, false);
            var cr = card.GetComponent<RectTransform>();
            cr.anchorMin = new Vector2(0.5f, 0.5f);
            cr.anchorMax = new Vector2(0.5f, 0.5f);
            cr.pivot = new Vector2(0.5f, 0.5f);
            cr.anchoredPosition = new Vector2(x, y);
            cr.sizeDelta = new Vector2(140, 190);

            var cardImg = card.GetComponent<Image>();
            cardImg.sprite = UIGraphics.RoundedRect;
            cardImg.type = Image.Type.Sliced;
            if (!unlocked)
                cardImg.color = new Color(0.12f, 0.12f, 0.14f, 0.85f);
            else if (isSelected)
                cardImg.color = new Color(0.25f, 0.55f, 0.95f, 1f);
            else
                cardImg.color = new Color(0.15f, 0.35f, 0.55f, 0.95f);

            var stripe = new GameObject("Stripe", typeof(RectTransform), typeof(Image));
            stripe.transform.SetParent(card.transform, false);
            var sr = stripe.GetComponent<RectTransform>();
            sr.anchorMin = new Vector2(0, 1);
            sr.anchorMax = new Vector2(1, 1);
            sr.pivot = new Vector2(0.5f, 1f);
            sr.offsetMin = new Vector2(0, -8);
            sr.offsetMax = new Vector2(0, 0);
            Color biomeCol = BiomeColorForLevel(i);
            stripe.GetComponent<Image>().color = unlocked ? biomeCol : new Color(0.3f, 0.3f, 0.3f, 0.6f);

            Label(card.transform, i.ToString(), 56, TextAnchor.MiddleCenter,
                  new Vector2(0.5f, 0.5f), new Vector2(0, 45), new Vector2(120, 70));
            Label(card.transform, lvl.biomeName.ToUpper(), 20, TextAnchor.MiddleCenter,
                  new Vector2(0.5f, 0.5f), new Vector2(0, -5), new Vector2(130, 30));
            Label(card.transform, unlocked ? lvl.GoalText() : "LOCKED", 15, TextAnchor.MiddleCenter,
                  new Vector2(0.5f, 0.5f), new Vector2(0, -35), new Vector2(130, 40));

            int stars = lvl.DifficultyStars();
            string dotStr = "";
            for (int s = 0; s < 3; s++) dotStr += (s < stars ? "●" : "○");
            Label(card.transform, dotStr, 14, TextAnchor.MiddleCenter,
                  new Vector2(0.5f, 0.5f), new Vector2(0, -65), new Vector2(120, 24))
                  .color = unlocked ? new Color(1f, 0.85f, 0.3f) : new Color(0.4f, 0.4f, 0.4f);

            if (completed)
                Label(card.transform, "★", 26, TextAnchor.MiddleCenter,
                      new Vector2(1f, 1f), new Vector2(-22, -22), new Vector2(40, 40))
                      .color = new Color(1f, 0.9f, 0.3f);

            int captured = i;
            card.GetComponent<Button>().onClick.AddListener(() =>
            {
                if (!LevelManager.Instance.IsLevelUnlocked(captured)) return;
                if (LevelManager.Instance.SelectedLevelIndex == captured)
                    LevelManager.Instance.StartSelected();
                else
                {
                    LevelManager.Instance.SelectLevel(captured);
                    RefreshLevelMenu();
                }
            });
            card.AddComponent<UIButtonAnim>();
        }

        var selLvl = LevelManager.Instance.GetLevel(selected);
        if (selLvl != null)
        {
            string selText = $"Level {selected} — {selLvl.title}\n"
                           + $"Biome: {selLvl.biomeName}\n"
                           + $"Goal: {selLvl.GoalText()}\n"
                           + $"Difficulty: {new string('●', selLvl.DifficultyStars())}";

            Label(levelMenuPanel.transform, selText, 26, TextAnchor.MiddleCenter,
                  new Vector2(0.5f, 0.5f), new Vector2(0, -110), new Vector2(900, 140));

            var playBtn = MakeStyledButton(levelMenuPanel.transform, "START LEVEL", new Vector2(0, -240), new Vector2(360, 80), 34,
                                           new Color(0.2f, 0.7f, 0.3f, 1f), Color.white);
            playBtn.GetComponent<Button>().onClick.AddListener(() => LevelManager.Instance.StartSelected());
        }

        MakeButton(levelMenuPanel.transform, "BACK", new Vector2(0.5f, 0.5f),
                   new Vector2(0, -340), new Vector2(200, 60), 26, () =>
                   {
                       levelMenuPanel.SetActive(false);
                       menuPanel.SetActive(true);
                   });
    }

    Color BiomeColorForLevel(int levelIndex)
    {
        if (BiomeManager.Instance != null)
        {
            var biomes = Resources.LoadAll<BiomeDefinition>("Biomes");
            if (biomes != null)
                foreach (var b in biomes)
                    if (b != null && b.levelIndex == levelIndex) return b.neonLine;
        }
        return new Color(0.5f, 0.7f, 1f);
    }

    GameObject MakeStyledButton(Transform parent, string label, Vector2 pos, Vector2 size, int fontSize,
                                Color baseColor, Color hoverColor)
    {
        var shadow = new GameObject(label + "Shadow", typeof(RectTransform), typeof(Image));
        shadow.transform.SetParent(parent, false);
        var shr = shadow.GetComponent<RectTransform>();
        shr.anchorMin = new Vector2(0.5f, 0.5f);
        shr.anchorMax = new Vector2(0.5f, 0.5f);
        shr.pivot = new Vector2(0.5f, 0.5f);
        shr.anchoredPosition = pos + new Vector2(0, -5);
        shr.sizeDelta = size + new Vector2(4, 4);
        var shImg = shadow.GetComponent<Image>();
        shImg.sprite = UIGraphics.RoundedRect;
        shImg.type = Image.Type.Sliced;
        shImg.color = new Color(0f, 0f, 0f, 0.45f);
        shImg.raycastTarget = false;

        var go = new GameObject(label + "Button", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0.5f, 0.5f);
        r.anchorMax = new Vector2(0.5f, 0.5f);
        r.pivot = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = pos;
        r.sizeDelta = size;

        var img = go.GetComponent<Image>();
        img.sprite = UIGraphics.RoundedRect;
        img.type = Image.Type.Sliced;
        img.color = baseColor;

        var btn = go.GetComponent<Button>();
        var colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = Color.white;
        colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
        colors.selectedColor = Color.white;
        colors.fadeDuration = 0.08f;
        btn.colors = colors;

        var t = Label(go.transform, label, fontSize, TextAnchor.MiddleCenter,
                      new Vector2(0.5f, 0.5f), Vector2.zero, size);
        t.fontStyle = FontStyle.Bold;

        go.AddComponent<UIButtonAnim>();
        return go;
    }

    void MakeToggle(Transform parent, string label, Vector2 anchor, Vector2 pos, bool initial, UnityEngine.Events.UnityAction<bool> onChange)
    {
        var go = new GameObject(label + "Toggle", typeof(RectTransform), typeof(Toggle));
        go.transform.SetParent(parent, false);
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = anchor; r.anchorMax = anchor;
        r.anchoredPosition = pos; r.sizeDelta = new Vector2(400, 50);

        var bg = new GameObject("BG", typeof(RectTransform), typeof(Image));
        bg.transform.SetParent(go.transform, false);
        var bgr = bg.GetComponent<RectTransform>();
        bgr.anchorMin = new Vector2(0, 0.5f); bgr.anchorMax = new Vector2(0, 0.5f);
        bgr.pivot = new Vector2(0, 0.5f);
        bgr.sizeDelta = new Vector2(40, 40); bgr.anchoredPosition = new Vector2(0, 0);
        bg.GetComponent<Image>().color = new Color(0.2f, 0.2f, 0.3f, 1f);

        var chk = new GameObject("Check", typeof(RectTransform), typeof(Image));
        chk.transform.SetParent(bg.transform, false);
        var cr = chk.GetComponent<RectTransform>();
        cr.anchorMin = cr.anchorMax = new Vector2(0.5f, 0.5f);
        cr.sizeDelta = new Vector2(28, 28);
        chk.GetComponent<Image>().color = new Color(0.3f, 0.9f, 0.4f);

        var t = go.GetComponent<Toggle>();
        t.targetGraphic = bg.GetComponent<Image>();
        t.graphic = chk.GetComponent<Image>();
        t.isOn = initial;
        t.onValueChanged.AddListener(onChange);

        Label(go.transform, label, 28, TextAnchor.MiddleLeft, new Vector2(0, 0.5f), new Vector2(60, 0), new Vector2(340, 50));
    }

    void MakeSlider(Transform parent, string label, Vector2 anchor, Vector2 pos, float min, float max, float initial, UnityEngine.Events.UnityAction<float> onChange)
    {
        var go = new GameObject(label + "Slider", typeof(RectTransform), typeof(Slider));
        go.transform.SetParent(parent, false);
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = anchor; r.anchorMax = anchor;
        r.anchoredPosition = pos; r.sizeDelta = new Vector2(400, 40);

        var bg = new GameObject("BG", typeof(RectTransform), typeof(Image));
        bg.transform.SetParent(go.transform, false);
        var bgr = bg.GetComponent<RectTransform>();
        bgr.anchorMin = new Vector2(0, 0.5f); bgr.anchorMax = new Vector2(1, 0.5f);
        bgr.offsetMin = new Vector2(0, -5); bgr.offsetMax = new Vector2(0, 5);
        bg.GetComponent<Image>().color = new Color(0.2f, 0.2f, 0.3f, 1f);

        var fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fill.transform.SetParent(bg.transform, false);
        var fr = fill.GetComponent<RectTransform>();
        fr.anchorMin = new Vector2(0, 0); fr.anchorMax = new Vector2(1, 1);
        fr.offsetMin = fr.offsetMax = Vector2.zero;
        fill.GetComponent<Image>().color = new Color(0.15f, 0.55f, 0.75f, 1f);

        var handle = new GameObject("Handle", typeof(RectTransform), typeof(Image));
        handle.transform.SetParent(go.transform, false);
        var hr = handle.GetComponent<RectTransform>();
        hr.sizeDelta = new Vector2(20, 30);
        handle.GetComponent<Image>().color = Color.white;

        var s = go.GetComponent<Slider>();
        s.fillRect = fr;
        s.handleRect = hr;
        s.targetGraphic = handle.GetComponent<Image>();
        s.direction = Slider.Direction.LeftToRight;
        s.minValue = min; s.maxValue = max; s.value = initial;
        s.onValueChanged.AddListener(onChange);

        Label(go.transform, label, 24, TextAnchor.MiddleLeft, new Vector2(0, 1f), new Vector2(0, 20), new Vector2(400, 40));
    }

    static EventSystem FindEventSystem() => EventSystem.current;
    static void Stretch(GameObject go) { var r = go.GetComponent<RectTransform>(); r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero; }
    GameObject Group(Transform parent, string name) { var go = new GameObject(name, typeof(RectTransform)); go.transform.SetParent(parent, false); Stretch(go); return go; }
    GameObject Panel(Transform parent, string name, Color c) { var go = new GameObject(name, typeof(RectTransform), typeof(Image)); go.transform.SetParent(parent, false); go.GetComponent<Image>().color = c; Stretch(go); go.AddComponent<UIPanelAnim>(); return go; }

    Text Label(Transform parent, string txt, int size, TextAnchor align, Vector2 anchor, Vector2 pos, Vector2 box)
    {
        var go = new GameObject("Label", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = anchor; r.anchorMax = anchor; r.pivot = anchor;
        r.anchoredPosition = pos; r.sizeDelta = box;
        var t = go.GetComponent<Text>();
        t.font = font; t.fontSize = size; t.alignment = align; t.color = Color.white; t.text = txt;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        t.supportRichText = true;
        return t;
    }

    Text MakeButton(Transform parent, string label, Vector2 anchor, Vector2 pos, Vector2 size, int fontSize, UnityEngine.Events.UnityAction action)
    {
        var go = new GameObject(label + "Button", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = anchor; r.anchorMax = anchor; r.pivot = new Vector2(0.5f, anchor.y >= 1f ? 1f : 0.5f);
        r.anchoredPosition = pos; r.sizeDelta = size;
        go.GetComponent<Image>().color = new Color(0.15f, 0.55f, 0.75f, 0.95f);
        go.GetComponent<Button>().onClick.AddListener(action);
        go.AddComponent<UIButtonAnim>();
        return Label(go.transform, label, fontSize, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Vector2.zero, size);
    }
}