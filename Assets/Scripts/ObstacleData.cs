using UnityEngine;

// Lecture 8b: obstacle tuning as a data asset.
// One asset per variant (0=JumpOver, 1=SlideUnder, 2=DodgeAround, 3=FlyingEnemy, 4=FallingHazard).
[CreateAssetMenu(menuName = "Afterlight/Obstacle Data", fileName = "ObstacleData")]
public class ObstacleData : ScriptableObject
{
    public string displayName;
    public Vector2 size = Vector2.one;
    public string spriteName = "crate";
    [Tooltip("Y position relative to groundTop for ground-based obstacles.")]
    public float yOffsetFromGround = 0.5f;
    [Tooltip("If true, spawned at sky height (y = 6) instead of groundTop + yOffsetFromGround.")]
    public bool spawnsAtSky;
}