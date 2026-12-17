using UnityEngine;

// IMPROVEMENT 3: Music & Sound
// Per-biome music loop + distinct jump/slide/hit/win/powerup sounds.
// Falls back to AudioSynth tones if no clips are in Resources/Sounds/.
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    AudioSource sfxSource;
    AudioSource musicSource;

    AudioClip jumpSound, coinSound, hitSound, powerupSound, slideSound, winSound;

    // Per-biome music
    AudioClip cityMusic, jungleMusic, desertMusic, iceMusic, volcanoMusic;
    BiomeShape currentMusicShape = (BiomeShape)(-1);

    void Awake()
    {
        Instance = this;

        // SFX source
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.volume = 0.55f;

        // Music source (looping, quieter)
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.volume = 0.30f;

        // SFX clips — try Resources, fall back to synth
        jumpSound = LoadOr("Sounds/jump", AudioSynth.Jump);
        coinSound = LoadOr("Sounds/coin", AudioSynth.Coin);
        hitSound = LoadOr("Sounds/hit", AudioSynth.Hit);
        powerupSound = LoadOr("Sounds/powerup", AudioSynth.PowerUp);
        slideSound = LoadOr("Sounds/slide", AudioSynth.Slide);
        winSound = LoadOr("Sounds/win", AudioSynth.Win);

        // Music clips per biome
        cityMusic = Resources.Load<AudioClip>("Sounds/Music/city");
        if (cityMusic == null) cityMusic = AudioSynth.MusicCity;   // ← fallback

        jungleMusic = Resources.Load<AudioClip>("Sounds/Music/jungle");
        desertMusic = Resources.Load<AudioClip>("Sounds/Music/desert");
        iceMusic = Resources.Load<AudioClip>("Sounds/Music/ice");
        volcanoMusic = Resources.Load<AudioClip>("Sounds/Music/volcano");
    }

    AudioClip LoadOr(string path, AudioClip fallback)
    {
        var loaded = Resources.Load<AudioClip>(path);
        return loaded != null ? loaded : fallback;
    }

    void OnEnable()
    {
        BiomeManager.BiomeChanged += OnBiomeChanged;
        GameEvents.RunWon += OnRunWon;
        GameEvents.RunEnded += OnRunEnded;
    }
    void OnDisable()
    {
        BiomeManager.BiomeChanged -= OnBiomeChanged;
        GameEvents.RunWon -= OnRunWon;
        GameEvents.RunEnded -= OnRunEnded;
    }

    void Start()
    {
        // Set initial music for biome 1 (City)
        var b = BiomeManager.Instance != null ? BiomeManager.Instance.Current : null;
        if (b != null) OnBiomeChanged(b);
    }

    void OnBiomeChanged(BiomeDefinition b)
    {
        if (b == null) return;
        if (b.shape == currentMusicShape) return;
        currentMusicShape = b.shape;

        AudioClip target = null;
        switch (b.shape)
        {
            case BiomeShape.City: target = cityMusic; break;
            case BiomeShape.Jungle: target = jungleMusic; break;
            case BiomeShape.Desert: target = desertMusic; break;
            case BiomeShape.Ice: target = iceMusic; break;
            case BiomeShape.Volcano: target = volcanoMusic; break;
        }

        if (target == null)
        {
            // No clip for this biome → silence music (SFX still work)
            musicSource.Stop();
            musicSource.clip = null;
            return;
        }

        if (musicSource.clip != target)
        {
            musicSource.clip = target;
            musicSource.Play();
        }
    }

    void OnRunWon() { PlayWin(); }
    void OnRunEnded() { /* no change needed — hit sounds already played */ }

    // ============ Public SFX API ============

    public void PlayJump() { Play(jumpSound); }
    public void PlayCoin() { Play(coinSound); }
    public void PlayHit() { Play(hitSound); }
    public void PlayPowerUp() { Play(powerupSound); }
    public void PlaySlide() { Play(slideSound); }
    public void PlayWin() { Play(winSound); }

    void Play(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
            sfxSource.PlayOneShot(clip);
    }
}