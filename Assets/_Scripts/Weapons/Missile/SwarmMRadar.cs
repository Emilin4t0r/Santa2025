using UnityEngine;

/// <summary>Seeker in the nose of a swarm missile. Looks at a cone in front of it.</summary>
public class SwarmMRadar : MonoBehaviour
{
    [Tooltip("Seconds between scans.")]
    public float scanFrequency;
    [Tooltip("How far it sees.")]
    [SerializeField] float range = 900f;
    [Tooltip("How far off its nose it sees, in degrees.")]
    [SerializeField, Range(0, 90)] float halfAngle = 30f;

    float nextTimeToScan;

    /// <summary>Returns whoever is closest to straight ahead, never the owner, or null.</summary>
    public Combatant Scan(Combatant owner)
    {
        if (Time.time < nextTimeToScan) return null;
        nextTimeToScan = Time.time + scanFrequency;

        Combatant best = null;
        float bestAngle = halfAngle;
        foreach (var candidate in Combatant.All)
        {
            if (candidate == owner || !candidate.IsAlive) continue;
            Vector3 offset = candidate.transform.position - transform.position;
            if (offset.sqrMagnitude > range * range) continue;
            float angle = Vector3.Angle(transform.forward, offset);
            if (angle > bestAngle) continue;
            bestAngle = angle;
            best = candidate;
        }
        return best;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        for (int i = 0; i < 12; i++)
            Gizmos.DrawRay(transform.position, transform.rotation * Quaternion.Euler(0, 0, i * 30) * Quaternion.Euler(halfAngle, 0, 0) * Vector3.forward * range);
    }
}
