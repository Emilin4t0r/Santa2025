using System;
using UnityEngine;

/// <summary>Decides what happens to damage before it counts. Online, that is up to the host.</summary>
public interface IDamageRoute
{
    /// <summary>Has to end in Health.Take, on every computer, or drop the damage.</summary>
    void Route(DamageInfo info);
}

/// <summary>Hit points of anything that can be shot down.</summary>
public class Health : MonoBehaviour
{
    [SerializeField] float max = 100f;

    float lost;

    public float Max => max;
    public float Current => max - lost;
    public bool IsDead => Current <= 0f;
    /// <summary>Null in single player: damage counts right away.</summary>
    public IDamageRoute DamageRoute { get; set; }
    /// <summary>0..100, for bars and labels.</summary>
    public float Percent => Mathf.Clamp01(Current / max) * 100f;

    /// <summary>Raised for every hit. DamageInfo.Amount is what was really taken, never more than was left.</summary>
    public event Action<DamageInfo> Damaged;
    /// <summary>Raised once per life, after Damaged.</summary>
    public event Action<DamageInfo> Died;

    public void ApplyDamage(DamageInfo info)
    {
        if (IsDead || info.Amount <= 0f) return;
        if (DamageRoute != null) DamageRoute.Route(info);
        else Take(info);
    }

    /// <summary>Damage that was already decided on. Only for a DamageRoute, everything else uses ApplyDamage.</summary>
    public void Take(DamageInfo info)
    {
        if (IsDead || info.Amount <= 0f) return;

        float taken = Mathf.Min(info.Amount, Current);
        // Not "lost += taken": rounding could leave a sliver of health on a killing blow
        lost = info.Amount >= Current ? max : lost + taken;

        var applied = new DamageInfo(taken, info.Attacker, info.Weapon);
        Damaged?.Invoke(applied);
        if (IsDead) Died?.Invoke(applied);
    }

    public void Restore() => lost = 0f;

    /// <summary>Takes over the health of the original without raising any events. For copies that appear later.</summary>
    public void CopyFrom(float current) => lost = max - current;
}
