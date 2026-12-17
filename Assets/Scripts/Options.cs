using UnityEngine;

// Lecture 7b: accessibility + audio options, persisted in PlayerPrefs.
public static class Options
{
    const string VolKey = "opt_vol";
    const string MuteKey = "opt_mute";
    const string ShakeKey = "opt_shake";

    public static float MasterVolume
    {
        get => PlayerPrefs.GetFloat(VolKey, 1f);
        set
        {
            PlayerPrefs.SetFloat(VolKey, Mathf.Clamp01(value));
            Apply();
        }
    }

    public static bool Muted
    {
        get => PlayerPrefs.GetInt(MuteKey, 0) == 1;
        set
        {
            PlayerPrefs.SetInt(MuteKey, value ? 1 : 0);
            Apply();
        }
    }

    public static bool ReducedShake
    {
        get => PlayerPrefs.GetInt(ShakeKey, 0) == 1;
        set => PlayerPrefs.SetInt(ShakeKey, value ? 1 : 0);
    }

    // Call once at startup; every setter also calls this automatically.
    public static void Apply()
    {
        AudioListener.volume = Muted ? 0f : MasterVolume;
    }
}