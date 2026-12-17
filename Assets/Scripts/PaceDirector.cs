using System.Collections;
using UnityEngine;

// Lecture 3a flow channel; Lecture 13 tunables.
public class PaceDirector : MonoBehaviour
{
    public enum Phase { Calm, Hard }

    [Header("Pacing Windows")]
    [Tooltip("Seconds of calm (sparser spawns) per cycle. Short to keep Medium's 40-energy goal reachable.")]
    [Range(1f, 10f)] public float calmDuration = 4f;

    [Tooltip("Seconds of hard (current rate) per cycle.")]
    [Range(5f, 30f)] public float hardDuration = 12f;

    public Phase Current { get; private set; } = Phase.Hard;

    Coroutine loop;

    void OnEnable()
    {
        GameEvents.RunStarted += StartLoop;
        GameEvents.RunEnded += StopLoop;
        GameEvents.RunWon += StopLoop;
    }
    void OnDisable()
    {
        GameEvents.RunStarted -= StartLoop;
        GameEvents.RunEnded -= StopLoop;
        GameEvents.RunWon -= StopLoop;
    }

    void StartLoop()
    {
        if (loop != null) StopCoroutine(loop);
        loop = StartCoroutine(Run());
    }
    void StopLoop()
    {
        if (loop != null) StopCoroutine(loop);
        loop = null;
        Current = Phase.Hard;
    }

    IEnumerator Run()
    {
        while (true)
        {
            Current = Phase.Calm;
            yield return new WaitForSeconds(calmDuration);
            Current = Phase.Hard;
            yield return new WaitForSeconds(hardDuration);
        }
    }
}