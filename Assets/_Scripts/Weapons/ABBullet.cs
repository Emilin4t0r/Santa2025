using UnityEngine;

/// <summary>Airburst round: explodes at the moment it is closest to its target.</summary>
public class ABBullet : Bullet
{
    public float blastRadius;
    public float burstDamageMod;

    Combatant fuseTarget;
    float lastDistance = float.PositiveInfinity;

    void FixedUpdate()
    {
        if (fuseTarget == null || !fuseTarget.IsAlive)
        {
            lastDistance = float.PositiveInfinity;
            // Without a lock, react to whoever comes close
            fuseTarget = LockedTarget != null && LockedTarget.IsAlive
                ? LockedTarget
                : Combatant.FindClosest(transform.position, blastRadius, Owner);
            if (fuseTarget == null) return;
        }

        float distance = Vector3.Distance(transform.position, fuseTarget.transform.position);
        if (distance > lastDistance)
        {
            AreaDamage.Apply(transform.position, blastRadius, Owner, d => (blastRadius - d) / burstDamageMod);
            KillBullet(hitCombatant: false);
        }
        lastDistance = distance;
    }
}
