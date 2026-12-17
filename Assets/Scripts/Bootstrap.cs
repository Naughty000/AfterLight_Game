using UnityEngine;
using UnityEngine.Rendering.Universal;

public static class Bootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        if (GameManager.Instance != null) return;

        Layers.SetupMatrix();

        Camera cam = Camera.main;
        if (cam == null)
        {
            var camGO = new GameObject("Main Camera");
            camGO.tag = "MainCamera";
            cam = camGO.AddComponent<Camera>();
            camGO.AddComponent<AudioListener>();
        }

        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.transform.position = new Vector3(0f, 0f, -10f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.03f, 0.04f, 0.12f);

        if (cam.GetComponent<UniversalAdditionalCameraData>() == null)
            cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
        var urpData = cam.GetUniversalAdditionalCameraData();
        if (urpData != null) urpData.renderPostProcessing = false;

        // Ground
        var ground = Art.Box("Ground", new Vector2(0f, -4f), new Vector2(60f, 2f), new Color(0.10f, 0.08f, 0.16f), 1);
        ground.layer = Layers.Ground;
        var gc = ground.AddComponent<BoxCollider2D>();
        gc.size = Vector2.one;

        // Player
        var player = Art.Box("Player", new Vector2(-4f, -2.45f), new Vector2(0.9f, 1f), new Color(0.2f, 0.9f, 0.9f), 3);
        player.layer = Layers.Player;
        player.tag = "Player";
        var pc = player.AddComponent<BoxCollider2D>();
        pc.size = new Vector2(0.7f, 0.9f);
        var rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        player.AddComponent<PlayerHealth>();
        player.AddComponent<PlayerController>();

        // Managers
        var managers = new GameObject("Managers");
        managers.AddComponent<GameManager>();
        managers.AddComponent<BiomeManager>();
        managers.AddComponent<LevelManager>();

        var dm = managers.AddComponent<DifficultyManager>();
        var pace = managers.AddComponent<PaceDirector>();
        dm.Pace = pace;

        managers.AddComponent<ScoreManager>();
        managers.AddComponent<PowerUpController>();
        managers.AddComponent<SpawnFactory>();
        managers.AddComponent<DayNightController>();
        managers.AddComponent<ScrollingDecor>();
        managers.AddComponent<UIManager>();
        managers.AddComponent<AudioManager>();
        managers.AddComponent<ParticleManager>();
        managers.AddComponent<TouchControls>();

        // Background stack
        managers.AddComponent<SkyGradient>();
        managers.AddComponent<StarField>();
        managers.AddComponent<MoonController>();
        managers.AddComponent<BackgroundDust>();
        managers.AddComponent<GroundBiomeTinter>();

        // Biome decorators — each activates only when its shape is active
        managers.AddComponent<JungleBiomeDecor>();
        managers.AddComponent<DesertBiomeDecor>();
        managers.AddComponent<IceBiomeDecor>();
        managers.AddComponent<VolcanoBiomeDecor>();
        managers.AddComponent<PolishVisuals>();

        // Level twist components — each activates only when its biome is active
        managers.AddComponent<IceSlippery>();
        managers.AddComponent<Sandstorm>();
        managers.AddComponent<VolcanoRocks>();

        managers.AddComponent<LivingBiomes>();


        managers.AddComponent<Missions>();
        managers.AddComponent<Outfits>();

        player.AddComponent<PlayerGlow>();
    }
}