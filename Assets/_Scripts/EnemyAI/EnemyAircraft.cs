using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Guns, visuals and dying of an AI aircraft. See EnemyPilot for how it flies.</summary>
[RequireComponent(typeof(Combatant), typeof(EnemyPilot))]
public class EnemyAircraft : MonoBehaviour
{
    const float TimeBetweenShots = 0.1f;
    const float BulletLifetime = 5f;
    const float FlashChance = 0.5f;
    const float FlashDuration = 0.02f;
    const float RollSpeed = 0.75f;
    const float TrailPauseOnRespawn = 1.25f;
    const float WreckLifetime = 10f;

    [Header("Guns")]
    public List<Transform> gunMuzzles;
    public GameObject bulletPrefab, muzzleFlashPrefab;
    public float shootForce;
    public float inaccuracy;
    [Tooltip("Shortest and longest pause between bursts.")]
    public Vector2 shootFrequency;
    [Tooltip("Fewest shots (inclusive) and most shots (exclusive).")]
    public Vector2 shotsPerBurst;
    [Tooltip("Shortest and longest hesitation after getting the target in front of the guns.")]
    public Vector2 reactionTime = new(0.2f, 2f);
    public EnemyGunsRange trackCollider;

    [Header("Visuals")]
    public Transform aircraftVisual;
    public float visualRollAmt;
    public TrailRenderer trail;
    public GameObject deathParticle;

    Combatant self;
    EnemyPilot pilot;
    Vector3 spawnPosition;
    Quaternion spawnRotation;
    Coroutine burst;
    AudioSource shootLoop;
    float nextShootTime;
    bool hadTargetInRange;

    void Awake()
    {
        self = GetComponent<Combatant>();
        pilot = GetComponent<EnemyPilot>();
        self.Health.Damaged += _ => pilot.BreakOff();
        self.Health.Died += _ => Die();
        spawnPosition = transform.position;
        spawnRotation = transform.rotation;
    }

    void Update()
    {
        bool inRange = trackCollider.TargetInRange;
        if (inRange && !hadTargetInRange)
            nextShootTime = Time.time + Random.Range(reactionTime.x, reactionTime.y);
        hadTargetInRange = inRange;

        if (inRange && burst == null && Time.time > nextShootTime)
        {
            nextShootTime = Time.time + Random.Range(shootFrequency.x, shootFrequency.y);
            burst = StartCoroutine(FireBurst(Random.Range((int)shotsPerBurst.x, (int)shotsPerBurst.y)));
        }

        float roll = Mathf.LerpAngle(aircraftVisual.localEulerAngles.z, pilot.TurnAmount * visualRollAmt, Time.deltaTime * RollSpeed);
        aircraftVisual.localEulerAngles = new Vector3(0f, 0f, roll);
    }

    IEnumerator FireBurst(int shots)
    {
        if (self.Target != null) self.Target.NotifyFiredUpon(self);
        shootLoop = SoundSpawner.SpawnSoundLoop(transform.position, transform, Sfx.EnemyShootLoop, 1);

        var pause = new WaitForSeconds(TimeBetweenShots);
        for (int i = 0; i < shots; i++)
        {
            Fire();
            yield return pause;
        }

        SoundSpawner.EndLoop(ref shootLoop);
        SoundSpawner.SpawnSound(transform.position, transform, Sfx.EnemyShootTail, 1, 0);
        burst = null;
    }

    void Fire()
    {
        foreach (var muzzle in gunMuzzles)
        {
            var bullet = Instantiate(bulletPrefab, muzzle.position, muzzle.rotation).GetComponent<Bullet>();
            bullet.Fire(self, Ballistics.Spread(muzzle, inaccuracy) * shootForce);
            Destroy(bullet.gameObject, BulletLifetime);

            if (Random.value > FlashChance) continue;
            var flash = Instantiate(muzzleFlashPrefab, muzzle.position, muzzle.rotation, muzzle);
            flash.transform.localScale = Vector3.one * Random.Range(2f, 3.5f);
            Destroy(flash, FlashDuration);
        }
    }

    void Die()
    {
        SoundSpawner.SpawnSound(transform.position, null, Sfx.EnemyExplode, 0, 0.1f, 0.9f);
        Destroy(Instantiate(deathParticle, transform.position, transform.rotation), WreckLifetime);

        if (burst != null) StopCoroutine(burst);
        burst = null;
        SoundSpawner.EndLoop(ref shootLoop);

        StartCoroutine(HideTrail());
        self.Respawn(spawnPosition, spawnRotation);
        pilot.ResetFlight();
    }

    /// <summary>So there is no trail from the wreck to the spawn point.</summary>
    IEnumerator HideTrail()
    {
        trail.emitting = false;
        trail.Clear();
        yield return new WaitForSeconds(TrailPauseOnRespawn);
        trail.Clear();
        trail.emitting = true;
    }
}
