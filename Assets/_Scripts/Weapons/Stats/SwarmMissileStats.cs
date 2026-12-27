using UnityEngine;

/// <summary>Missiles that find their own target.</summary>
[CreateAssetMenu(menuName = "Santa/Stats/Swarm Missile")]
public class SwarmMissileStats : MissileStats
{
    [Header("Firing")]
    [Tooltip("Seconds between launches.")]
    public float fireRate = 0.075f;

    [Header("Seeker")]
    [Tooltip("How far it sees, in metres.")]
    public float seekerRange = 200;
    [Tooltip("How far off its nose it sees, in degrees.")]
    [Range(0, 90)] public float seekerHalfAngle = 30;
    [Tooltip("Seconds between scans.")]
    public float scanInterval = 0.1f;

    [Header("Without a target")]
    public float deviationMagnitude = 0.1f;
    [Tooltip("Seconds between deviations.")]
    public float deviationFrequency = 0.01f;
    [Tooltip("Never points further than this away from the direction it was launched in, in degrees.")]
    public float wanderCone = 15;
    [Tooltip("How strongly it is pulled back to that direction after every deviation. 0 = wanders freely, 1 = flies straight.")]
    [Range(0, 1)] public float straightness = 0.05f;

    [Header("With a target")]
    [Tooltip("Like Deviation Magnitude, but while it follows a target. Fades out on the last stretch.")]
    public float homingDeviation = 0.04f;
    [Tooltip("Inside this distance to the target it flies straight at it.")]
    public float finalApproach = 200;
}
