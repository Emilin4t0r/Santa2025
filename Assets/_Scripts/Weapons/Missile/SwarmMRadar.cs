using UnityEngine;

/// <summary>Seeker in the nose of a swarm missile. Looks at a cone in front of it.</summary>
public class SwarmMRadar : MonoBehaviour
{
    float nextTimeToScan;
    MissileBase missile;

    void Awake() => missile = GetComponent<MissileBase>();

    /// <summary>Returns whoever is closest to straight ahead, never the owner, or null.</summary>
    public Combatant Scan(Combatant owner, SwarmMissileStats stats)
    {
        if (Time.time < nextTimeToScan) return null;
        nextTimeToScan = Time.time + stats.scanInterval;

        Combatant best = null;
        float bestAngle = stats.seekerHalfAngle;
        foreach (var candidate in Combatant.All)
        {
            if (candidate == owner || !candidate.IsAlive || !missile.CanFind(candidate)) continue;
            Vector3 offset = candidate.transform.position - transform.position;
            if (offset.sqrMagnitude > stats.seekerRange * stats.seekerRange) continue;
            float angle = Vector3.Angle(transform.forward, offset);
            if (angle > bestAngle) continue;
            bestAngle = angle;
            best = candidate;
        }
        return best;
    }

    void OnDrawGizmosSelected()
    {
        // Has its stats only while it is mounted or flying
        if (GetComponent<SwarmMissile>().Stats is not SwarmMissileStats stats) return;
        Gizmos.color = Color.green;
        for (int i = 0; i < 12; i++)
            Gizmos.DrawRay(transform.position, transform.rotation * Quaternion.Euler(0, 0, i * 30) * Quaternion.Euler(stats.seekerHalfAngle, 0, 0) * Vector3.forward * stats.seekerRange);
    }
}
