using System;
using UnityEngine;

/// <summary>
/// The numbers to balance a weapon with. Prefabs only hold references, like effects and models.
/// Read at the moment they are needed, so changes during Play mode work immediately (and are kept).
/// </summary>
public abstract class WeaponStats : ScriptableObject
{
    [Tooltip("How messages about a kill call it. Shared by all weapons with these stats, 29 letters at most.")]
    public string killName;
}

[Serializable]
public struct ShakeSettings
{
    public float magnitude, roughness;
    [Tooltip("Seconds.")]
    public float fadeOut;
}

/// <summary>Everything that fires a Bullet.</summary>
public abstract class BulletStats : WeaponStats
{
    [Header("Bullets")]
    [Tooltip("Metres per second.")]
    public float muzzleSpeed = 1000;
    [Tooltip("Random spread. 0.01 = up to 1 m off at 100 m.")]
    public float inaccuracy = 0.01f;
    [Tooltip("Seconds until a bullet disappears. Together with the speed this is the range.")]
    public float bulletLifetime = 5;
    public float damage = 10;
    [Tooltip("Random share of the damage that is added or removed. 0.5 = 50% to 150%.")]
    [Range(0, 1)] public float damageSpread;
    [Tooltip("How often a bullet bounces off the ground instead of exploding.")]
    [Range(0, 1)] public float ricochetChance;
}

public abstract class MissileStats : WeaponStats
{
    [Header("Flight")]
    [Tooltip("Speed at launch in m/s, on top of the speed of the aircraft.")]
    public float thrust = 50;
    [Tooltip("Speed gained per second.")]
    public float acceleration = 50;
    public float maxSpeed = 500;
    [Tooltip("Degrees per second.")]
    public float turnSpeed = 60;
    [Tooltip("Seconds until it explodes by itself.")]
    public float lifeTime = 10;
    [Tooltip("Seconds of falling before it starts to fly and steer.")]
    public float armingDelay = 0.5f;

    [Header("Damage")]
    [Tooltip("Least and most damage to everyone in the blast.")]
    public Vector2 damageRange = new(10, 20);
    [Tooltip("Size of the blast, in metres.")]
    public float damageRadius = 10;
    [Tooltip("Goes off within this distance of its target. Keep it below the damage radius.")]
    public float fuseRadius = 8;

    [Header("Look and feel")]
    public float explosionEffectSize = 10;
    public float visualRotationSpeed = 250;
    public float visualSizeOnLaunch = 1;
    public ShakeSettings launchShake;
}
