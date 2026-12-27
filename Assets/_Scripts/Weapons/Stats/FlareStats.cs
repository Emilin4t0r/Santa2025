using UnityEngine;

[CreateAssetMenu(menuName = "Santa/Stats/Flares")]
public class FlareStats : WeaponStats
{
    [Tooltip("Seconds between launches.")]
    public float fireRate = 1;
    public int flaresPerLaunch = 2;
    public float launchForce = 10;
    [Tooltip("Seconds until a flare disappears.")]
    public float flareLifetime = 10;
    public ShakeSettings launchShake;
}
