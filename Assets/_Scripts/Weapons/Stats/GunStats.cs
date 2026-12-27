using UnityEngine;

/// <summary>Guns of the player.</summary>
[CreateAssetMenu(menuName = "Santa/Stats/Gun")]
public class GunStats : BulletStats
{
    [Header("Firing")]
    public int ammoPerGun = 100;
    [Tooltip("Seconds between shots.")]
    public float fireRate = 0.1f;

    [Header("Auto aim")]
    [Tooltip("Whether the guns follow the lead point of the locked target. Can be overruled during a match with Guns.UseAutoAim.")]
    public bool useAutoAim = true;
    [Tooltip("How far the guns can turn, in degrees. 0 = not at all.")]
    public float autoAimAngle;
    [Tooltip("Degrees per second.")]
    public float autoAimSpeed = 30;
    [Tooltip("Slow drift around the target while auto aiming: how far off at most, in degrees. 1 degree is 10 m at 600 m. 0 = none.")]
    [Min(0)] public float swayAngle = 0.35f;
    [Tooltip("How fast it drifts. About the number of direction changes per second.")]
    [Min(0)] public float swaySpeed = 0.5f;
    [Tooltip("Quick shaking on top of the sway: how far off at most, in degrees. 0 = none.")]
    [Min(0)] public float jitterAngle = 0.08f;
    [Tooltip("How fast it shakes. About the number of direction changes per second.")]
    [Min(0)] public float jitterSpeed = 8;

    [Header("Airburst (only for bullets with an ABBullet)")]
    [Tooltip("Size of the blast, in metres.")]
    public float blastRadius;
    [Tooltip("Damage in the middle of the blast. Drops to 0 at its edge.")]
    public float blastDamage;

    [Header("Look and feel")]
    public ShakeSettings cameraShake;
    public float gunAnimSpeed = 2.5f;
    public float muzzleFlashScale = 1;
    public float shootVolume = 0.8f;
}
