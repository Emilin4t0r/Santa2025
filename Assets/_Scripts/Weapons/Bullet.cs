using UnityEngine;

public class Bullet : MonoBehaviour
{
    const float TrailDelay = 0.02f;
    const float HitEffectLifetime = 2f;

    [Tooltip("Effect when hitting anything.")]
    public GameObject bulletHit;
    [Tooltip("Optional effect when hitting a combatant.")]
    public GameObject altBulletHit;
    public string hitSoundName;
    [Tooltip("Only play the sound when a combatant is hit.")]
    public bool soundOnlyOnCombatants;
    public float hitSoundPitchSpread = 0.5f;

    // The effect is placed a few frames back, so it doesn't end up inside whatever was hit
    Vector3 lastPos, secondLastPos, thirdLastPos;
    GameObject trail;
    bool spent;

    public Combatant Owner { get; private set; }
    protected BulletStats Stats { get; private set; }
    /// <summary>What the shooter had locked when firing. Null if nothing.</summary>
    protected Combatant LockedTarget { get; private set; }

    void Awake()
    {
        trail = transform.Find("Trail").gameObject;
        if (trail.activeSelf)
        {
            trail.SetActive(false);
            Invoke(nameof(ShowTrail), TrailDelay);
        }
    }

    public void Fire(Combatant owner, BulletStats stats, Vector3 direction, Combatant lockedTarget = null)
    {
        Owner = owner;
        Stats = stats;
        LockedTarget = lockedTarget;
        lastPos = secondLastPos = thirdLastPos = transform.position;
        GetComponent<Rigidbody>().AddForce(direction * stats.muzzleSpeed, ForceMode.VelocityChange);
        Destroy(gameObject, stats.bulletLifetime);
    }

    void Update()
    {
        thirdLastPos = secondLastPos;
        secondLastPos = lastPos;
        lastPos = transform.position;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (spent) return;

        var victim = collision.gameObject.GetComponentInParent<Combatant>();
        if (victim != null && victim != Owner)
        {
            float amount = Stats.damage * Random.Range(1f - Stats.damageSpread, 1f + Stats.damageSpread);
            victim.Health.ApplyDamage(new DamageInfo(amount, Owner, Stats.killName));
            KillBullet(hitCombatant: true);
        }
        else if (Random.value >= Stats.ricochetChance)
        {
            KillBullet(hitCombatant: false);
        }
    }

    protected void KillBullet(bool hitCombatant)
    {
        if (spent) return;
        spent = true;

        var effect = hitCombatant && altBulletHit != null ? altBulletHit : bulletHit;
        var hit = Instantiate(effect, thirdLastPos, Quaternion.Euler(-transform.forward));
        hit.transform.localScale = Vector3.one * Random.Range(0.75f, 1.25f);
        Destroy(hit, HitEffectLifetime);

        if (hitCombatant || !soundOnlyOnCombatants)
            SoundPool.Play(hitSoundName, thirdLastPos, 0.75f, hitSoundPitchSpread, spatial: true);

        Destroy(gameObject);
    }

    void ShowTrail() => trail.SetActive(true);
}
