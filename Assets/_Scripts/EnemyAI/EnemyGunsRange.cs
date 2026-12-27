using UnityEngine;

/// <summary>Checks who is in the cone in front of the guns, and warns them.</summary>
public class EnemyGunsRange : MonoBehaviour
{
    Combatant self;
    EnemyGunStats stats;
    float nextCheckTime;

    /// <summary>True while the pilot's current target can be shot at.</summary>
    public bool TargetInRange { get; private set; }

    void Awake()
    {
        self = GetComponentInParent<Combatant>();
        stats = GetComponentInParent<EnemyAircraft>().GunStats;
    }

    void FixedUpdate()
    {
        if (Time.time < nextCheckTime) return;
        nextCheckTime = Time.time + stats.detectionInterval;

        TargetInRange = false;
        foreach (var other in Combatant.All)
        {
            if (other == self) continue;
            bool inCone = other.IsAlive && IsInCone(other.transform.position);
            other.SetGunThreat(self, inCone);
            if (inCone && other == self.Target) TargetInRange = true;
        }
    }

    bool IsInCone(Vector3 point)
    {
        Vector3 toPoint = point - transform.position;
        return toPoint.sqrMagnitude <= stats.range * stats.range && Vector3.Angle(transform.forward, toPoint) <= stats.coneAngle * 0.5f;
    }

    void OnDrawGizmosSelected()
    {
        var stats = GetComponentInParent<EnemyAircraft>().GunStats;
        if (stats == null) return;
        Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.25f);
        Gizmos.DrawWireSphere(transform.position, stats.range);
        Gizmos.DrawRay(transform.position, Quaternion.AngleAxis(-stats.coneAngle * 0.5f, transform.up) * transform.forward * stats.range);
        Gizmos.DrawRay(transform.position, Quaternion.AngleAxis(stats.coneAngle * 0.5f, transform.up) * transform.forward * stats.range);
    }
}
