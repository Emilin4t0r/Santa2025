using UnityEngine;

public class Bullet : MonoBehaviour
{
    const float TrailDelay = 0.02f;
    const float HitEffectLifetime = 2f;
    const float RicochetChance = 0.1f;

    [Tooltip("Effect when hitting anything.")]
    public GameObject bulletHit;
    [Tooltip("Optional effect when hitting a combatant.")]
    public GameObject altBulletHit;
    public float damage = 1;
    [Tooltip("Random share of the damage that is added or removed. 0.5 = 50% to 150%.")]
    [Range(0, 1)] public float damageSpread;
    [Tooltip("Now and then bounces off the ground.")]
    public bool doRandomRicochets;
    public string hitSoundName;
    [Tooltip("Only play the sound when a combatant is hit.")]
    public bool soundOnlyOnCombatants;
    public float hitSoundPitchSpread = 0.5f;

    // The effect is placed a few frames back, so it doesn't end up inside whatever was hit
    Vector3 lastPos, secondLastPos, thirdLastPos;
    GameObject trail;
    bool spent;

    public Combatant Owner { get; private set; }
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

    public void Fire(Combatant owner, Vector3 impulse, Combatant lockedTarget = null)
    {
        Owner = owner;
        LockedTarget = lockedTarget;
        lastPos = secondLastPos = thirdLastPos = transform.position;
        GetComponent<Rigidbody>().AddForce(impulse, ForceMode.Impulse);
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
            float amount = damage * Random.Range(1f - damageSpread, 1f + damageSpread);
            victim.Health.ApplyDamage(new DamageInfo(amount, Owner));
            KillBullet(hitCombatant: true);
        }
        else if (!doRandomRicochets || Random.value > RicochetChance)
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
