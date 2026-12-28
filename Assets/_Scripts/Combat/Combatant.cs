using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Anything that fights, player or AI. Weapons, radar and AI only deal with Combatants,
/// so none of them need to know how many players there are or which one is local.
/// </summary>
[DefaultExecutionOrder(-90)]
[RequireComponent(typeof(Health))]
public class Combatant : MonoBehaviour
{
    static readonly List<Combatant> all = new();
    /// <summary>Every active combatant in the scene.</summary>
    public static IReadOnlyList<Combatant> All => all;

    readonly List<Combatant> attackers = new();
    readonly List<Combatant> gunThreats = new();
    readonly List<MissileBase> incomingMissiles = new();

    Combatant target;
    Vector3 lastPosition;

    public Health Health { get; private set; }
    public bool IsAlive => isActiveAndEnabled && !Health.IsDead;
    /// <summary>Goes up on every respawn. Lets a missile notice that its target is a new life.</summary>
    public int Life { get; private set; }
    /// <summary>Time of the last decoy. Missiles launched before it can't find this combatant any more.</summary>
    public float DecoyedAt { get; private set; } = float.NegativeInfinity;
    /// <summary>False for copies of somebody who is flown on another computer.</summary>
    public bool IsControlledHere { get; set; } = true;
    /// <summary>Flown by a person, here or on another computer.</summary>
    public bool IsPlayer { get; private set; }
    /// <summary>Name of the pilot. Empty for AI, and in single player.</summary>
    public string DisplayName { get; set; } = "";
    public string NameInMessages => string.IsNullOrEmpty(DisplayName) ? "EVIL SANTA" : DisplayName;
    public float RespawnedAt { get; private set; } = float.NegativeInfinity;
    public float Score { get; private set; }

    /// <summary>
    /// Measured from the position, because AI aircraft are not moved by their rigidbody.
    /// For copies it comes from the computer that flies the original.
    /// </summary>
    public Vector3 Velocity { get; private set; }

    /// <summary>Everyone who currently has this combatant as their Target.</summary>
    public IReadOnlyList<Combatant> Attackers => attackers;
    /// <summary>Everyone who currently has this combatant in front of their guns.</summary>
    public IReadOnlyList<Combatant> GunThreats => gunThreats;
    /// <summary>Missiles that are after this combatant and getting closer.</summary>
    public IReadOnlyList<MissileBase> IncomingMissiles => incomingMissiles;

    public event Action<float> ScoreChanged;
    public event Action GunThreatsChanged;
    /// <summary>Starts a new life at another place.</summary>
    public event Action Respawned;
    /// <summary>The current target dropped countermeasures.</summary>
    public event Action Decoyed;

    /// <summary>Who this combatant is hunting.</summary>
    public Combatant Target
    {
        get => target;
        set
        {
            if (target == value) return;
            if (target != null) target.attackers.Remove(this);
            target = value;
            if (target != null) target.attackers.Add(this);
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => all.Clear();

    void Awake()
    {
        Health = GetComponent<Health>();
        IsPlayer = TryGetComponent(out PlayerAircraft _);
        lastPosition = transform.position;
        Health.Damaged += CreditAttacker;
        Health.Died += OnDied;
    }

    void OnEnable() => all.Add(this);

    void OnDisable()
    {
        all.Remove(this);
        LeaveFight();
    }

    void FixedUpdate()
    {
        if (!IsControlledHere) return;
        Velocity = (transform.position - lastPosition) / Time.fixedDeltaTime;
        lastPosition = transform.position;
    }

    /// <summary>For copies, which only move when an update arrives and can't be measured.</summary>
    public void SetCopiedVelocity(Vector3 velocity) => Velocity = velocity;

    public void AddScore(float amount)
    {
        Score += amount;
        ScoreChanged?.Invoke(Score);
    }

    public void SetGunThreat(Combatant attacker, bool isThreat)
    {
        if (gunThreats.Contains(attacker) == isThreat) return;
        if (isThreat) gunThreats.Add(attacker);
        else gunThreats.Remove(attacker);
        GunThreatsChanged?.Invoke();
    }

    /// <summary>Only for missiles, which report themselves.</summary>
    public void SetIncoming(MissileBase missile, bool isIncoming)
    {
        incomingMissiles.Remove(missile);
        if (isIncoming) incomingMissiles.Add(missile);
    }

    /// <summary>Shakes off everyone who is hunting this combatant.</summary>
    public void DropDecoy()
    {
        DecoyedAt = Time.time;
        // Attackers let go of their target in response, which changes the list
        foreach (var attacker in attackers.ToArray())
            attacker.Decoyed?.Invoke();
    }

    /// <summary>Starts a new life with full health at the given place. Copies follow the original there.</summary>
    public void Respawn(Vector3 position, Quaternion rotation)
    {
        if (IsControlledHere) transform.SetPositionAndRotation(position, rotation);
        lastPosition = position;
        Velocity = Vector3.zero;
        Life++;
        RespawnedAt = Time.time;
        Health.Restore();
        Respawned?.Invoke();
    }

    /// <summary>Takes over what happened so far. For copies that appear later than the original.</summary>
    public void CatchUp(int life, float health, float score)
    {
        Life = life;
        Health.CopyFrom(health);
        AddScore(score - Score);
    }

    /// <summary>Closest living combatant to a point, or null.</summary>
    public static Combatant FindClosest(Vector3 point, float range, Combatant exclude)
    {
        Combatant closest = null;
        float best = range * range;
        foreach (var c in all)
        {
            if (c == exclude || !c.IsAlive) continue;
            float sqr = (c.transform.position - point).sqrMagnitude;
            if (sqr > best) continue;
            best = sqr;
            closest = c;
        }
        return closest;
    }

    void CreditAttacker(DamageInfo info)
    {
        if (info.Attacker != null && info.Attacker != this) info.Attacker.AddScore(info.Amount);
    }

    void OnDied(DamageInfo info) => LeaveFight();

    void LeaveFight()
    {
        Target = null;
        foreach (var other in all) other.SetGunThreat(this, false);
        foreach (var attacker in attackers.ToArray()) attacker.Target = null;
        if (gunThreats.Count == 0) return;
        gunThreats.Clear();
        GunThreatsChanged?.Invoke();
    }
}
