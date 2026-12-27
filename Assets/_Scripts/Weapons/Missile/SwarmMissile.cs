using UnityEngine;

/// <summary>Unguided until its own radar finds somebody. Wobbles on the way.</summary>
[RequireComponent(typeof(SwarmMRadar))]
public class SwarmMissile : MissileBase
{
    [Header("Swarm missile")]
    public float deviationMagnitude;
    public float deviationFrequency;
    [Tooltip("Without a target it never points further than this away from the direction it was launched in, in degrees.")]
    [SerializeField] float wanderCone = 15f;
    [Tooltip("How strongly it is pulled back to that direction after every deviation. 0 = wanders freely, 1 = flies straight.")]
    [SerializeField, Range(0, 1)] float straightness = 0.05f;
    [Tooltip("Like Deviation Magnitude, but while it follows a target. Fades out on the last stretch.")]
    [SerializeField] float homingDeviation = 0.04f;
    [Tooltip("Inside this distance to the target it flies straight at it.")]
    [SerializeField] float finalApproach = 200f;
    [Tooltip("Goes off when it passes the target within this distance.")]
    [SerializeField] float fuseRadius = 8f;

    SwarmMRadar radar;
    Vector3 launchDirection;
    float nextTimeToDeviate;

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
            Target = radar.Scan(Owner);

        var target = Target;
        if (target != null)
        {
            if (PassesNow(target))
            {
                Detonate();
                return;
            }
            float distance = Vector3.Distance(transform.position, target.transform.position);
            Wobble(homingDeviation * Mathf.Clamp01(distance / finalApproach - 1f));
            Ballistics.TryGetIntercept(transform.position, Speed, target.transform.position, target.Velocity, out var aimPoint);
            TurnTowards(aimPoint - transform.position);
        }
        else if (Time.time > nextTimeToDeviate)
        {
            nextTimeToDeviate = Time.time + deviationFrequency;
            Deviate();
        }
    }

    void Deviate()
    {
        // Comes out of a turn after losing its target: fly back into the cone first
        if (Vector3.Angle(launchDirection, transform.forward) > wanderCone + 1f)
        {
            TurnTowards(launchDirection);
            return;
        }
        Wobble(deviationMagnitude);
        Vector3 direction = Vector3.Slerp(transform.forward, launchDirection, straightness);
        direction = Vector3.RotateTowards(launchDirection, direction, wanderCone * Mathf.Deg2Rad, 0);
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
        return (offset - closing * Mathf.Max(time, 0)).sqrMagnitude < fuseRadius * fuseRadius;
    }
}
