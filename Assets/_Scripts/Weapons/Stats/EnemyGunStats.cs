using UnityEngine;

/// <summary>Guns of AI aircraft, and how eagerly they use them.</summary>
[CreateAssetMenu(menuName = "Santa/Stats/Enemy Gun")]
public class EnemyGunStats : BulletStats
{
    [Header("Firing")]
    [Tooltip("Seconds between the shots of a burst.")]
    public float fireRate = 0.1f;
    [Tooltip("Fewest shots (inclusive) and most shots (exclusive).")]
    public Vector2 shotsPerBurst = new(1, 14);
    [Tooltip("Shortest and longest pause between bursts, in seconds.")]
    public Vector2 burstPause = new(0.5f, 5);
    [Tooltip("Shortest and longest hesitation after getting the target in front of the guns, in seconds.")]
    public Vector2 reactionTime = new(0.2f, 2);

    [Header("Aiming")]
    [Tooltip("Only shoots at targets closer than this, in metres.")]
    public float range = 1250;
    [Tooltip("Only shoots at targets in this cone. Full angle: 60 = 30 degrees to each side.")]
    [Range(1, 180)] public float coneAngle = 54;
    [Tooltip("Seconds between checks for targets. 0 = every physics step.")]
    public float detectionInterval = 0.1f;
    [Tooltip("How far the guns turn to lead the target, in degrees: pitch, yaw, roll.")]
    public Vector3 turnLimits = new(5, 5, 5);
}
