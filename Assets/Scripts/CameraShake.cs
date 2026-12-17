using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    [Header("Shake")]
    [Tooltip("Seconds the full-amplitude shake lasts on a hit.")]
    [Range(0.05f, 1f)] public float fullShakeTime = 0.2f;

    [Tooltip("Seconds the reduced-shake (accessibility) setting keeps the shake.")]
    [Range(0.01f, 0.5f)] public float reducedShakeTime = 0.05f;

    [Tooltip("Peak offset (world units) applied at full amplitude.")]
    [Range(0.05f, 1f)] public float amplitude = 0.2f;

    [Tooltip("Amplitude multiplier when reduced shake is on.")]
    [Range(0f, 1f)] public float reducedMultiplier = 0.25f;

    Vector3 originalPos;
    float shakeTime = 0f;

    void Awake()
    {
        Instance = this;
        originalPos = transform.position;
    }

    public void Shake()
    {
        shakeTime = Options.ReducedShake ? reducedShakeTime : fullShakeTime;
    }

    void LateUpdate()
    {
        if (shakeTime > 0)
        {
            float mult = Options.ReducedShake ? reducedMultiplier : 1f;
            float offsetX = Random.Range(-amplitude, amplitude) * mult;
            float offsetY = Random.Range(-amplitude, amplitude) * mult;

            transform.position = new Vector3(originalPos.x + offsetX, originalPos.y + offsetY, originalPos.z);

            shakeTime -= Time.deltaTime;

            if (shakeTime <= 0)
                transform.position = originalPos;
        }
    }
}