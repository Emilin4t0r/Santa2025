using UnityEngine;

/// <summary>Checks who is in the cone in front of the guns, and warns them.</summary>
public class EnemyGunsRange : MonoBehaviour
{
    [Tooltip("Max distance to detect targets")]
    public float radius = 50f;
    [Tooltip("Full cone angle in degrees (e.g. 60 => 30 degrees to each side)")]
    [Range(1f, 180f)] public float coneAngle = 60f;
    [Tooltip("How often (seconds) to run the detection check. Set to 0 to check every physics step.")]
    public float detectionInterval = 0.1f;

    Combatant self;
    float nextCheckTime;

    /// <summary>True while the pilot's current target can be shot at.</summary>
    public bool TargetInRange { get; private set; }

    void Awake() => self = GetComponentInParent<Combatant>();

    void FixedUpdate()
    {
        if (Time.time < nextCheckTime) return;
        nextCheckTime = Time.time + detectionInterval;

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
        return toPoint.sqrMagnitude <= radius * radius && Vector3.Angle(transform.forward, toPoint) <= coneAngle * 0.5f;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.25f);
        Gizmos.DrawWireSphere(transform.position, radius);
        Gizmos.DrawRay(transform.position, Quaternion.AngleAxis(-coneAngle * 0.5f, transform.up) * transform.forward * radius);
        Gizmos.DrawRay(transform.position, Quaternion.AngleAxis(coneAngle * 0.5f, transform.up) * transform.forward * radius);
    }
}
