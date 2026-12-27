using UnityEngine;

/// <summary>Missiles that need a lock.</summary>
[CreateAssetMenu(menuName = "Santa/Stats/Guided Missile")]
public class GuidedMissileStats : MissileStats
{
    [Header("Lock")]
    [Tooltip("Seconds of seeking before the lock.")]
    public float timeToLock = 1;
    [Tooltip("Needs the bracket on the target the whole time.")]
    public bool requireRadarLock = true;

    [Header("Guidance")]
    [Tooltip("Navigation constant (N). Typical 2-5. Higher = more aggressive lead.")]
    public float navigationConstant = 3;

    [Header("Thrusters")]
    [Tooltip("Seconds after the launch.")]
    public float activateThrustersDelay = 0.2f;
    public ShakeSettings thrusterShake;
    public float launchSoundVolume = 1;
}
