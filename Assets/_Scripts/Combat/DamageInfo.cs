using UnityEngine;

/// <summary>One hit. Always carries who caused it, so score and kill credit go to the right pilot.</summary>
public readonly struct DamageInfo
{
    public readonly float Amount;
    /// <summary>Who caused it. Null for the environment.</summary>
    public readonly Combatant Attacker;
    /// <summary>What they hit with, for messages. Empty for the environment.</summary>
    public readonly string Weapon;

    public DamageInfo(float amount, Combatant attacker, string weapon = "")
    {
        Amount = amount;
        Attacker = attacker;
        Weapon = weapon ?? "";
    }
}
