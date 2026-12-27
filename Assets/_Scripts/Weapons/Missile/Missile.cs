using UnityEngine;

/// <summary>Guided missile that needs a lock. Uses proportional navigation.</summary>
public class Missile : MissileBase
{
    [Header("Guided missile")]
    public string launchSound;

    PlayerAircraft launcher;

    GuidedMissileStats Guided => (GuidedMissileStats)Stats;

    protected override void OnLaunched()
    {
        launcher = Owner.GetComponent<PlayerAircraft>();
        SoundSpawner.SpawnSound(transform.position, transform, launchSound, launcher != null ? launcher.SoundBlend : 1, 0.1f, Guided.launchSoundVolume);
        Invoke(nameof(ActivateThrusters), Guided.activateThrustersDelay);
    }

    void ActivateThrusters()
    {
        pointLight.SetActive(true);
        if (launcher != null) launcher.ShakeCamera(Guided.thrusterShake);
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
            Vector3 command = Guided.navigationConstant * Vector3.Cross(lineOfSightRate, velocity);
            TurnTowards(velocity + command * Time.fixedDeltaTime);
        }

        if (toTarget.magnitude <= Stats.fuseRadius) Detonate();
    }
}
