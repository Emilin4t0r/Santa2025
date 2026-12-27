using UnityEngine;

/// <summary>Automatic cannons. All barrels of the group fire together.</summary>
public class Guns : WeaponSystem
{
    const float BulletLifetime = 5f;
    const float FlashDuration = 0.01f;
    const float FlashChance = 1f / 3f;
    const float ShakeInterval = 1f / 60f;
    const int MaxShotsPerFrame = 4;

    public GameObject bulletPrefab;
    public float shootForce;
    [Tooltip("Seconds between shots.")]
    public float fireRate;
    public float inaccuracy;
    public float gunAnimSpeed;
    [Tooltip("Magnitude, roughness, fade out time.")]
    public Vector3 camShakeValues;
    public Transform shootSoundParent;
    public float origMzfScale;
    public int ammoPerGun;
    [Tooltip("Prefix of the _start, _loop and _tail sounds.")]
    public string caliberForAudio;
    public float shootVolume = 0.8f;
    [Tooltip("The guns follow the lead point of the locked target up to this many degrees. 0 = fixed guns.")]
    [SerializeField] float autoAimAngle;
    [Tooltip("Degrees per second.")]
    [SerializeField] float autoAimSpeed = 30f;

    GunBarrel[] barrels = System.Array.Empty<GunBarrel>();
    AudioSource loopSound;
    bool firing;
    float nextShot, nextShake;

    public override bool IsGun => true;
    /// <summary>Bullets weigh 1 kg, so the impulse is also their speed.</summary>
    public float MuzzleSpeed => shootForce;

    public override void Reload()
    {
        barrels = GetComponentsInChildren<GunBarrel>();
        Ammo = barrels.Length * ammoPerGun;
    }

    void Update()
    {
        var input = CanOperate && IsSelected ? Owner.Input.Current : default;

        if (autoAimAngle > 0) Aim();
        if (input.FirePressed && Ammo == 0) PlayEmptyClick();
        SetFiring(input.FireHeld && Ammo > 0);
        if (!firing) return;

        // Several shots per frame if frames are long, so the rate of fire doesn't depend on the frame rate
        nextShot = Mathf.Max(nextShot, Time.time - fireRate * MaxShotsPerFrame);
        while (nextShot <= Time.time && Ammo > 0)
        {
            Fire();
            nextShot += fireRate;
        }
        if (Time.time >= nextShake)
        {
            nextShake = Time.time + ShakeInterval;
            Owner.ShakeCamera(camShakeValues.x, camShakeValues.y, camShakeValues.z);
        }
    }

    void OnDisable() => SetFiring(false);

    protected override void OnDeselected() => SetFiring(false);

    void Aim()
    {
        var target = Owner != null && IsSelected ? Owner.LockedTarget : null;
        foreach (var barrel in barrels)
        {
            if (barrel == null) continue;
            Vector3? direction = null;
            if (target != null)
            {
                // Every gun has its own lead point, so they converge on the target
                Vector3 muzzle = barrel.Muzzle.position;
                Ballistics.TryGetIntercept(muzzle, MuzzleSpeed, target.transform.position, target.Velocity, out var lead);
                direction = lead - muzzle;
            }
            barrel.AimAt(direction, autoAimAngle, autoAimSpeed);
        }
    }

    void Fire()
    {
        foreach (var barrel in barrels)
        {
            if (Ammo == 0) return;
            var direction = Ballistics.Spread(barrel.Muzzle, inaccuracy);
            var bullet = Instantiate(bulletPrefab, barrel.Muzzle.position, barrel.Muzzle.rotation).GetComponent<Bullet>();
            bullet.Fire(Owner.Combatant, direction * shootForce, Owner.LockedTarget);
            Destroy(bullet.gameObject, BulletLifetime);

            if (Random.value < FlashChance) StartCoroutine(barrel.Flash(origMzfScale, FlashDuration));
            Ammo--;
        }
    }

    void SetFiring(bool value)
    {
        if (firing == value) return;
        firing = value;

        foreach (var barrel in barrels)
            if (barrel != null) barrel.SetFiring(firing, gunAnimSpeed);

        if (firing)
        {
            // Time before the trigger was pulled doesn't count as missed shots
            nextShot = Mathf.Max(nextShot, Time.time);

            // Not every caliber has a start sound
            string start = caliberForAudio + "_start";
            if (SoundLibrary.TryGetClip(start, out _))
                SoundSpawner.SpawnSound(transform.position, shootSoundParent, start, 0, 0.1f, shootVolume);
            loopSound = SoundSpawner.SpawnSoundLoop(transform.position, shootSoundParent, caliberForAudio + "_loop", 0, shootVolume);
        }
        else
        {
            SoundSpawner.EndLoop(ref loopSound);
            if (gameObject.activeInHierarchy)
                SoundSpawner.SpawnSound(transform.position, transform, caliberForAudio + "_tail", 0, 0);
        }
    }
}
