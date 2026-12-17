using UnityEngine;

// Procedural fallback sounds — used when no AudioClip is in Resources.
// Lets the game have audible feedback even before assets are imported.
public static class AudioSynth
{
    static AudioClip jumpClip;
    static AudioClip coinClip;
    static AudioClip hitClip;
    static AudioClip powerupClip;
    static AudioClip slideClip;
    static AudioClip winClip;
    static AudioClip musicLoop;

    public static AudioClip Jump => jumpClip ?? (jumpClip = MakeTone("synth_jump", 520f, 880f, 0.12f, 0.35f));
    public static AudioClip Coin => coinClip ?? (coinClip = MakeTone("synth_coin", 880f, 1320f, 0.08f, 0.30f));
    public static AudioClip Hit => hitClip ?? (hitClip = MakeTone("synth_hit", 220f, 110f, 0.20f, 0.55f));
    public static AudioClip PowerUp => powerupClip ?? (powerupClip = MakeArpeggio("synth_powerup", new[] { 440f, 660f, 880f, 1320f }, 0.05f, 0.35f));
    public static AudioClip Slide => slideClip ?? (slideClip = MakeSweep("synth_slide", 340f, 180f, 0.18f, 0.30f));
    public static AudioClip Win => winClip ?? (winClip = MakeArpeggio("synth_win", new[] { 523f, 659f, 784f, 1046f }, 0.10f, 0.45f));


    public static AudioClip MusicCity => musicCity ?? (musicCity = MakeMusicLoop("music_city", 220f, 4f));
    static AudioClip musicCity;

    // Generate a simple looping arpeggio as placeholder music
    static AudioClip MakeMusicLoop(string name, float baseFreq, float duration)
    {
        int sr = 44100;
        int n = (int)(sr * duration);
        float[] data = new float[n];
        float[] notes = { 1f, 1.5f, 2f, 1.5f, 1.25f, 1f, 1.5f, 2f };   // relative to baseFreq
        float noteLen = duration / notes.Length;
        int perNote = (int)(sr * noteLen);

        for (int noteIdx = 0; noteIdx < notes.Length; noteIdx++)
        {
            int start = noteIdx * perNote;
            float freq = baseFreq * notes[noteIdx];
            for (int i = 0; i < perNote && start + i < n; i++)
            {
                float t = i / (float)sr;
                float env = Mathf.Exp(-t * 4f);
                data[start + i] += Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.25f;
            }
        }
        var clip = AudioClip.Create(name, n, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }
    // Simple two-tone sweep (start → end freq), exponential decay
    static AudioClip MakeTone(string name, float freqStart, float freqEnd, float duration, float volume)
    {
        int sr = 44100;
        int n = (int)(sr * duration);
        float[] data = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)sr;
            float p = t / duration;
            float freq = Mathf.Lerp(freqStart, freqEnd, p);
            float env = Mathf.Exp(-t * 6f);
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * volume;
        }
        var clip = AudioClip.Create(name, n, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }

    // Frequency sweep with slide feel
    static AudioClip MakeSweep(string name, float freqStart, float freqEnd, float duration, float volume)
    {
        int sr = 44100;
        int n = (int)(sr * duration);
        float[] data = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)sr;
            float p = t / duration;
            float freq = Mathf.Lerp(freqStart, freqEnd, p);
            // Envelope: quick attack, slow decay
            float env = p < 0.05f ? p / 0.05f : Mathf.Exp(-(p - 0.05f) * 8f);
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * volume;
        }
        var clip = AudioClip.Create(name, n, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }

    // Sequence of notes (arpeggio)
    static AudioClip MakeArpeggio(string name, float[] freqs, float noteDuration, float volume)
    {
        int sr = 44100;
        int totalSamples = (int)(sr * noteDuration * freqs.Length);
        float[] data = new float[totalSamples];
        int perNote = (int)(sr * noteDuration);
        for (int n = 0; n < freqs.Length; n++)
        {
            int start = n * perNote;
            for (int i = 0; i < perNote; i++)
            {
                float t = i / (float)sr;
                float env = Mathf.Exp(-t * 10f);
                data[start + i] = Mathf.Sin(2f * Mathf.PI * freqs[n] * t) * env * volume;
            }
        }
        var clip = AudioClip.Create(name, totalSamples, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }
}