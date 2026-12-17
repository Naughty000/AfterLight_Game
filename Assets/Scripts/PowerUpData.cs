using UnityEngine;

// Lecture 8b: power-up tuning as a data asset.
[CreateAssetMenu(menuName = "Afterlight/PowerUp Data", fileName = "PowerUpData")]
public class PowerUpData : ScriptableObject
{
    public PowerUpType type;
    public string spriteName = "shield";
    public float duration = 8f;
}