using UnityEngine;

/// <summary>One hit. Always carries who caused it, so score and kill credit go to the right pilot.</summary>
public readonly struct DamageInfo
{
    public readonly float Amount;
    /// <summary>Who caused it. Null for the environment.</summary>
    public readonly Combatant Attacker;

    public DamageInfo(float amount, Combatant attacker)
    {
        Amount = amount;
        Attacker = attacker;
    }
}
