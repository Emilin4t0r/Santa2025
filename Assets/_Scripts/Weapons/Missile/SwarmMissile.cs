using UnityEngine;

/// <summary>Unguided until its own radar finds somebody. Wobbles on the way.</summary>
[RequireComponent(typeof(SwarmMRadar))]
public class SwarmMissile : MissileBase
{
    SwarmMRadar radar;
    Vector3 launchDirection;
    float nextTimeToDeviate;

    SwarmMissileStats Swarm => (SwarmMissileStats)Stats;

    protected override void OnLaunched()
    {
        radar = GetComponent<SwarmMRadar>();
        launchDirection = transform.forward;
        pointLight.SetActive(true);
        SoundPool.Play(Sfx.SwarmLaunch, transform.position);
        Deviate();
    }

    protected override void Steer()
    {
        if (Target == null && IsArmed)
            Target = radar.Scan(Owner, Swarm);

        var target = Target;
        if (target != null)
        {
            if (PassesNow(target))
            {
                Detonate();
                return;
            }
            float distance = Vector3.Distance(transform.position, target.transform.position);
            Wobble(Swarm.homingDeviation * Mathf.Clamp01(distance / Swarm.finalApproach - 1f));
            Ballistics.TryGetIntercept(transform.position, Speed, target.transform.position, target.Velocity, out var aimPoint);
            TurnTowards(aimPoint - transform.position);
        }
        else if (Time.time > nextTimeToDeviate)
        {
            nextTimeToDeviate = Time.time + Swarm.deviationFrequency;
            Deviate();
        }
    }

    void Deviate()
    {
        // Comes out of a turn after losing its target: fly back into the cone first
        if (Vector3.Angle(launchDirection, transform.forward) > Swarm.wanderCone + 1f)
        {
            TurnTowards(launchDirection);
            return;
        }
        Wobble(Swarm.deviationMagnitude);
        Vector3 direction = Vector3.Slerp(transform.forward, launchDirection, Swarm.straightness);
        direction = Vector3.RotateTowards(launchDirection, direction, Swarm.wanderCone * Mathf.Deg2Rad, 0);
        transform.rotation = Quaternion.LookRotation(direction);
    }

    void Wobble(float magnitude) =>
        transform.rotation = Quaternion.LookRotation(transform.forward + Random.insideUnitSphere * magnitude);

    /// <summary>Whether it gets closest to the target during this physics step. A trigger would miss that at this speed.</summary>
    bool PassesNow(Combatant target)
    {
        Vector3 offset = target.transform.position - transform.position;
        Vector3 closing = Velocity - target.Velocity;
        float time = Vector3.Dot(offset, closing) / Mathf.Max(closing.sqrMagnitude, 0.01f);
        if (time > Time.fixedDeltaTime) return false;
        return (offset - closing * Mathf.Max(time, 0)).sqrMagnitude < Stats.fuseRadius * Stats.fuseRadius;
    }
}
