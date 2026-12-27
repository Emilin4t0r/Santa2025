using UnityEngine;

/// <summary>Turns the guns a few degrees to lead the target.</summary>
public class EnemyGunsTargeter : MonoBehaviour
{
    [Header("Rotation Limits")]
    public float pitchLimit = 5f;
    public float yawLimit = 5f;
    public float rollLimit = 5f;

    [Tooltip("Speed of the projectile (units/sec). If <= 0, no leading is applied.")]
    public float projectileSpeed = 40f;

    Combatant self;

    void Awake() => self = GetComponentInParent<Combatant>();

    void LateUpdate()
    {
        var target = self.Target;
        if (target == null) return;

        // Falls back to the target itself if it can't be hit
        Ballistics.TryGetIntercept(transform.position, projectileSpeed, target.transform.position, target.Velocity, out var aimPoint);
        Vector3 direction = aimPoint - transform.position;
        if (direction.sqrMagnitude < 1e-6f) return;

        Vector3 local = (Quaternion.Inverse(transform.parent.rotation) * Quaternion.LookRotation(direction)).eulerAngles;
        transform.localRotation = Quaternion.Euler(
            ClampAngle(local.x, pitchLimit),
            ClampAngle(local.y, yawLimit),
            ClampAngle(local.z, rollLimit));
    }

    static float ClampAngle(float angle, float limit) =>
        Mathf.Clamp(Mathf.DeltaAngle(0, angle), -limit, limit);
}
