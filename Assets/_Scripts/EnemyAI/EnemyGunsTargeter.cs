using UnityEngine;

/// <summary>Turns the guns a few degrees to lead the target.</summary>
public class EnemyGunsTargeter : MonoBehaviour
{
    Combatant self;
    EnemyGunStats stats;

    void Awake()
    {
        self = GetComponentInParent<Combatant>();
        stats = GetComponentInParent<EnemyAircraft>().GunStats;
    }

    void LateUpdate()
    {
        var target = self.Target;
        if (target == null) return;

        // Falls back to the target itself if it can't be hit
        Ballistics.TryGetIntercept(transform.position, stats.muzzleSpeed, target.transform.position, target.Velocity, out var aimPoint);
        Vector3 direction = aimPoint - transform.position;
        if (direction.sqrMagnitude < 1e-6f) return;

        Vector3 local = (Quaternion.Inverse(transform.parent.rotation) * Quaternion.LookRotation(direction)).eulerAngles;
        transform.localRotation = Quaternion.Euler(
            ClampAngle(local.x, stats.turnLimits.x),
            ClampAngle(local.y, stats.turnLimits.y),
            ClampAngle(local.z, stats.turnLimits.z));
    }

    static float ClampAngle(float angle, float limit) =>
        Mathf.Clamp(Mathf.DeltaAngle(0, angle), -limit, limit);
}
