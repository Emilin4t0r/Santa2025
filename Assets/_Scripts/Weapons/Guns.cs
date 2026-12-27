using UnityEngine;

/// <summary>Automatic cannons. All barrels of the group fire together.</summary>
public class Guns : WeaponSystem
{
    const float FlashDuration = 0.01f;
    const float FlashChance = 1f / 3f;
    const float ShakeInterval = 1f / 60f;
    const int MaxShotsPerFrame = 4;
    const float SwayFadeTime = 0.5f;

    public GameObject bulletPrefab;
    public Transform shootSoundParent;
    [Tooltip("Prefix of the _start, _loop and _tail sounds.")]
    public string caliberForAudio;

    GunBarrel[] barrels = System.Array.Empty<GunBarrel>();
    AudioSource loopSound;
    bool firing;
    float nextShot, nextShake;
    bool? useAutoAim;
    float swayAmount, swayPhase, jitterPhase;
    // So that not all guns sway the same way
    float swaySeed;

    GunStats Gun => (GunStats)Stats;

    public override bool IsGun => true;
    public bool IsFiring => firing;
    public float MuzzleSpeed => Gun.muzzleSpeed;

    /// <summary>
    /// Whether the guns follow the locked target. Comes from the stats until something in the game sets it,
    /// which lasts until the end of the match and doesn't change the stats.
    /// </summary>
    public bool UseAutoAim
    {
        get => useAutoAim ?? Gun.useAutoAim;
        set => useAutoAim = value;
    }

    /// <summary>How far the guns can turn towards a target right now, in degrees. 0 without auto aim.</summary>
    public float AutoAimAngle => UseAutoAim ? Gun.autoAimAngle : 0;

    /// <summary>Middle of the hits at a distance, the way the guns point right now.</summary>
    public bool TryGetHitPoint(float range, out Vector3 point)
    {
        point = Vector3.zero;
        int count = 0;
        foreach (var barrel in barrels)
        {
            if (barrel == null) continue;
            point += barrel.Muzzle.position + barrel.Muzzle.forward * range;
            count++;
        }
        if (count > 0) point = point / count + GetDrop(range);
        return count > 0;
    }

    /// <summary>How far rounds have fallen after a distance.</summary>
    Vector3 GetDrop(float range)
    {
        float time = range / MuzzleSpeed;
        return Physics.gravity * (time * time / 2);
    }

    void Awake() => swaySeed = Random.Range(0f, 100f);

    public override void Reload()
    {
        barrels = GetComponentsInChildren<GunBarrel>();
        Ammo = barrels.Length == 0 ? 0 : barrels.Length * Gun.ammoPerGun;
    }

    void Update()
    {
        if (barrels.Length == 0) return;
        var input = CanOperate && IsSelected ? Owner.Input.Current : default;

        Aim();
        if (input.FirePressed && Ammo == 0) PlayEmptyClick();
        SetFiring(input.FireHeld && Ammo > 0);
        if (!firing) return;

        // Several shots per frame if frames are long, so the rate of fire doesn't depend on the frame rate
        nextShot = Mathf.Max(nextShot, Time.time - Gun.fireRate * MaxShotsPerFrame);
        while (nextShot <= Time.time && Ammo > 0)
        {
            Fire();
            nextShot += Gun.fireRate;
        }
        if (Time.time >= nextShake)
        {
            nextShake = Time.time + ShakeInterval;
            Owner.ShakeCamera(Gun.cameraShake);
        }
    }

    void OnDisable() => SetFiring(false);

    protected override void OnDeselected() => SetFiring(false);

    void Aim()
    {
        var target = Owner != null && IsSelected && AutoAimAngle > 0 ? Owner.LockedTarget : null;
        var sway = GetSway(target != null);
        foreach (var barrel in barrels)
        {
            if (barrel == null) continue;
            Vector3? direction = null;
            if (target != null)
            {
                // Every gun has its own lead point, so they converge on the target
                Vector3 muzzle = barrel.Muzzle.position;
                Ballistics.TryGetIntercept(muzzle, MuzzleSpeed, target.transform.position, target.Velocity, out var lead);
                direction = lead - muzzle - GetDrop(Vector3.Distance(muzzle, lead));
            }
            barrel.AimAt(direction, AutoAimAngle, Gun.autoAimSpeed, sway);
        }
    }

    /// <summary>How far the guns are off right now, in degrees. All barrels together, so the crosshair shows it.</summary>
    Vector2 GetSway(bool aiming)
    {
        swayAmount = Mathf.MoveTowards(swayAmount, aiming ? 1 : 0, Time.deltaTime / SwayFadeTime);
        swayPhase += Gun.swaySpeed * Time.deltaTime;
        jitterPhase += Gun.jitterSpeed * Time.deltaTime;
        if (swayAmount == 0) return Vector2.zero;
        return swayAmount * (Gun.swayAngle * Noise(swayPhase, swaySeed) + Gun.jitterAngle * Noise(jitterPhase, swaySeed + 50));
    }

    /// <summary>Smooth random movement inside a circle with a radius of 1.</summary>
    static Vector2 Noise(float phase, float seed) => Vector2.ClampMagnitude(new Vector2(
        Mathf.PerlinNoise(phase, seed + 0.37f) * 2 - 1,
        Mathf.PerlinNoise(phase, seed + 20.71f) * 2 - 1) * 1.4f, 1);

    void Fire()
    {
        foreach (var barrel in barrels)
        {
            if (Ammo == 0) return;
            var direction = Ballistics.Spread(barrel.Muzzle, Gun.inaccuracy);
            var bullet = Instantiate(bulletPrefab, barrel.Muzzle.position, barrel.Muzzle.rotation).GetComponent<Bullet>();
            bullet.Fire(Owner.Combatant, Gun, direction, Owner.LockedTarget);

            if (Random.value < FlashChance) StartCoroutine(barrel.Flash(Gun.muzzleFlashScale, FlashDuration));
            // Copies fire for as long as the original does, and never run dry on their own
            if (Owner.IsLocal) Ammo--;
        }
    }

    void SetFiring(bool value)
    {
        if (firing == value) return;
        firing = value;

        foreach (var barrel in barrels)
            if (barrel != null) barrel.SetFiring(firing, Gun.gunAnimSpeed);

        if (firing)
        {
            // Time before the trigger was pulled doesn't count as missed shots
            nextShot = Mathf.Max(nextShot, Time.time);

            // Not every caliber has a start sound
            string start = caliberForAudio + "_start";
            if (SoundLibrary.TryGetClip(start, out _))
                SoundSpawner.SpawnSound(transform.position, shootSoundParent, start, Owner.SoundBlend, 0.1f, Gun.shootVolume);
            loopSound = SoundSpawner.SpawnSoundLoop(transform.position, shootSoundParent, caliberForAudio + "_loop", Owner.SoundBlend, Gun.shootVolume);
        }
        else
        {
            SoundSpawner.EndLoop(ref loopSound);
            if (gameObject.activeInHierarchy)
                SoundSpawner.SpawnSound(transform.position, transform, caliberForAudio + "_tail", Owner.SoundBlend, 0);
        }
    }
}
