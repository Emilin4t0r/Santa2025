using UnityEngine;

/// <summary>
/// Common flight of all missiles: drops from the rail, arms, then flies along its nose.
/// Subclasses decide where to point. Disabled while it is on the hardpoint.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public abstract class MissileBase : MonoBehaviour
{
    const float MinSpeed = 10f;
    const float EffectLifetime = 7f;

    [Header("Flight")]
    public float thrust;
    public float acceleration;
    public float maxSpeed;
    [Tooltip("Degrees per second.")]
    public float turnSpeed;
    public float lifeTime = 5;
    [Tooltip("Seconds of falling before it starts to fly and steer.")]
    public float armingDelay = 0.7f;

    [Header("Damage")]
    public Vector2 damageRange;
    public float damageRadius;

    [Header("Visuals")]
    [Tooltip("The part of the model that spins.")]
    public GameObject rotator;
    public float visualRotationSpeed;
    public float visualSizeOnLaunch = 1;
    public GameObject pointLight;
    public GameObject finsToHide;
    public GameObject explosion;
    public float explosionEffectSize = 0.5f;

    Rigidbody body;
    Combatant target;
    int targetLife;
    float age, launchSpeed;
    bool exploded;

    protected Combatant Owner { get; private set; }
    protected bool IsArmed => age >= armingDelay;
    protected float Speed => Mathf.Clamp(thrust + launchSpeed, MinSpeed, maxSpeed);
    protected Vector3 Velocity => body.linearVelocity;

    /// <summary>Null as soon as the target was shot down, even if it has respawned since.</summary>
    protected Combatant Target
    {
        get => target != null && target.IsAlive && target.Life == targetLife ? target : null;
        set
        {
            target = value;
            targetLife = value != null ? value.Life : 0;
        }
    }

    public void HideFins()
    {
        if (finsToHide != null) finsToHide.SetActive(false);
    }

    /// <summary>Takes the missile off its hardpoint and lets it go.</summary>
    /// <param name="lockedTarget">Null for missiles that find their own target.</param>
    public void Launch(Combatant owner, Combatant lockedTarget)
    {
        Owner = owner;
        Target = lockedTarget;
        transform.SetParent(null);
        enabled = true;

        body = GetComponent<Rigidbody>();
        body.isKinematic = false;
        body.linearVelocity = owner.Velocity;
        launchSpeed = owner.Velocity.magnitude;

        GetComponent<Collider>().enabled = true;
        GetComponentInChildren<TrailRenderer>().enabled = true;
        if (finsToHide != null) finsToHide.SetActive(true);
        rotator.transform.localScale = Vector3.one * visualSizeOnLaunch;
        OnLaunched();
    }

    protected abstract void OnLaunched();
    /// <summary>Called every physics step. Turns the missile, and may detonate it.</summary>
    protected abstract void Steer();

    void FixedUpdate()
    {
        if (exploded || body == null) return;

        age += Time.fixedDeltaTime;
        thrust += acceleration * Time.fixedDeltaTime;

        Steer();
        if (exploded) return;

        if (IsArmed)
        {
            body.linearVelocity = transform.forward * Speed;
        }
        else
        {
            // Still falling: only the horizontal speed comes from the engine
            Vector3 velocity = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized * Speed;
            velocity.y = body.linearVelocity.y;
            body.linearVelocity = velocity;
        }

        rotator.transform.Rotate(0, 0, -visualRotationSpeed * Time.fixedDeltaTime);
        if (age > lifeTime) Explode();
    }

    protected void TurnTowards(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.0001f) return;
        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), turnSpeed * Time.fixedDeltaTime);
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        if (enabled && other.CompareTag(GameTags.Ground)) Explode();
    }

    protected void Detonate()
    {
        if (exploded) return;
        AreaDamage.Apply(transform.position, damageRadius, Owner, _ => Random.Range(damageRange.x, damageRange.y));
        Explode();
    }

    void Explode()
    {
        if (exploded) return;
        exploded = true;
        var effect = Instantiate(explosion, transform.position, Quaternion.identity);
        effect.transform.localScale *= explosionEffectSize * Random.Range(0.8f, 1.2f);
        Destroy(effect, EffectLifetime);
        Helpers.ExplosionSound(transform.position);
        Destroy(gameObject);
    }
}
