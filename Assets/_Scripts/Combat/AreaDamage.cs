using System;
using UnityEngine;

public static class AreaDamage
{
    /// <summary>Damages every combatant within radius, except the attacker.</summary>
    /// <param name="damageAt">Returns the damage for a distance from the centre.</param>
    public static void Apply(Vector3 centre, float radius, Combatant attacker, string weapon, Func<float, float> damageAt)
    {
        // Backwards, because a death can remove its combatant from the list
        for (int i = Combatant.All.Count - 1; i >= 0; i--)
        {
            if (i >= Combatant.All.Count) continue;
            var victim = Combatant.All[i];
            if (victim == attacker) continue;
            float distance = Vector3.Distance(centre, victim.transform.position);
            if (distance < radius)
                victim.Health.ApplyDamage(new DamageInfo(damageAt(distance), attacker, weapon));
        }
    }
}
