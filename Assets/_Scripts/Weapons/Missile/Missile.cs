using UnityEngine;

/// <summary>Guided missile that needs a lock. Uses proportional navigation.</summary>
public class Missile : MissileBase
{
    // Goes off a little before the edge of the blast, so the target is well inside it
    const float ProximityFactor = 0.8f;

    [Header("Guided missile")]
    [Tooltip("Navigation constant (N). Typical 2-5. Higher = more aggressive lead.")]
    public float navigationConstant = 3f;
    public float activateThrustersDelay = 0.2f;
    public string launchSound;
    public float launchSoundVolume;

    PlayerAircraft launcher;

    protected override void OnLaunched()
    {
        SoundSpawner.SpawnSound(transform.position, transform, launchSound, 0, 0.1f, launchSoundVolume);
        launcher = Owner.GetComponent<PlayerAircraft>();
        Invoke(nameof(ActivateThrusters), activateThrustersDelay);
    }

    void ActivateThrusters()
    {
        pointLight.SetActive(true);
        if (launcher != null) launcher.ShakeCamera(4, 8, 0.5f);
    }

    protected override void Steer()
    {
        var target = Target;
        if (target == null) return;

        Vector3 toTarget = target.transform.position - transform.position;
        if (IsArmed)
        {
            // Turn in proportion to how fast the line of sight to the target rotates
            Vector3 velocity = Velocity.sqrMagnitude < 0.01f ? transform.forward * Speed : Velocity;
            Vector3 lineOfSightRate = Vector3.Cross(toTarget, target.Velocity - velocity) / Mathf.Max(toTarget.sqrMagnitude, 0.0001f);
            Vector3 command = navigationConstant * Vector3.Cross(lineOfSightRate, velocity);
            TurnTowards(velocity + command * Time.fixedDeltaTime);
        }

        if (toTarget.magnitude <= damageRadius * ProximityFactor) Detonate();
    }
}
