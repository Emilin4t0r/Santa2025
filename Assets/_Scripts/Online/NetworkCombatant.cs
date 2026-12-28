using System;
using Unity.Collections;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

/// <summary>
/// Makes a Combatant the same on every computer: speed, target, damage and new lives.
/// Its owner flies it. Damage is reported by whoever flies the attacker, because they see best what they hit, and
/// counts once the host has passed it on to everybody. All other copies of a bullet or missile are only for show.
/// </summary>
[RequireComponent(typeof(Combatant), typeof(NetworkTransform))]
public class NetworkCombatant : NetworkBehaviour, IDamageRoute
{
    const ulong Nobody = ulong.MaxValue;

    struct Motion : INetworkSerializeByMemcpy, IEquatable<Motion>
    {
        public Vector3 velocity;
        public ulong target;

        public bool Equals(Motion other) => velocity == other.velocity && target == other.target;
    }

    readonly NetworkVariable<Motion> motion = new(new Motion { target = Nobody }, writePerm: NetworkVariableWritePermission.Owner);

    public Combatant Combatant { get; private set; }
    public bool IsPlayer => Combatant.IsPlayer;
    public string Name => Combatant.NameInMessages;

    void Awake()
    {
        Combatant = GetComponent<Combatant>();
    }

    /// <summary>For somebody who needed longer to load, and missed the first hits.</summary>
    protected override void OnSynchronize<T>(ref BufferSerializer<T> serializer)
    {
        int life = Combatant.Life;
        float health = Combatant.Health.Current, score = Combatant.Score;
        serializer.SerializeValue(ref life);
        serializer.SerializeValue(ref health);
        serializer.SerializeValue(ref score);
        if (serializer.IsReader) Combatant.CatchUp(life, health, score);
    }

    public override void OnNetworkSpawn()
    {
        Combatant.IsControlledHere = IsOwner;
        Combatant.Health.DamageRoute = this;
        Combatant.Health.Died += OnDied;
        if (IsOwner) Combatant.Respawned += Teleport;
    }

    void FixedUpdate()
    {
        if (!IsSpawned) return;
        if (IsOwner)
        {
            motion.Value = new Motion { velocity = Combatant.Velocity, target = GetId(Combatant.Target) };
            return;
        }
        Combatant.SetCopiedVelocity(motion.Value.velocity);
        var target = Find(motion.Value.target);
        Combatant.Target = target != null && target.Combatant.IsAlive ? target.Combatant : null;
    }

    // Without this the copies would fly all the way to the new place
    void Teleport() => GetComponent<NetworkTransform>().Teleport(transform.position, transform.rotation, transform.localScale);

    void OnDied(DamageInfo info)
    {
        if (OnlineMatch.Instance != null)
            OnlineMatch.Instance.OnShotDown(this, info.Attacker != null ? info.Attacker.GetComponent<NetworkCombatant>() : null, info.Weapon);
    }

    // ---- Damage

    void IDamageRoute.Route(DamageInfo info)
    {
        if (!IsSpawned) return;
        // Somebody who is gone by now can't report anything
        if (info.Attacker == null && !ReferenceEquals(info.Attacker, null)) return;

        var attacker = info.Attacker != null ? info.Attacker.GetComponent<NetworkCombatant>() : null;
        if (!(attacker != null ? attacker : this).IsOwner) return;

        ulong attackerId = attacker != null ? attacker.NetworkObjectId : Nobody;
        if (IsServer) Confirm(info.Amount, attackerId, info.Weapon);
        else RequestDamageRpc(info.Amount, attackerId, info.Weapon, Combatant.Life);
    }

    /// <param name="life">Hits on the previous life are dropped.</param>
    [Rpc(SendTo.Server)]
    void RequestDamageRpc(float amount, ulong attackerId, FixedString32Bytes weapon, int life, RpcParams rpc = default)
    {
        var attacker = Find(attackerId);
        if (attackerId != Nobody && attacker == null) return;
        // Everybody only reports for their own aircraft
        if ((attacker != null ? attacker : this).OwnerClientId != rpc.Receive.SenderClientId) return;
        if (life != Combatant.Life || Combatant.Health.IsDead || !(amount > 0)) return;
        Confirm(amount, attackerId, weapon);
    }

    /// <summary>Host only. The results are final once the clock has run out.</summary>
    void Confirm(float amount, ulong attackerId, FixedString32Bytes weapon)
    {
        if (MatchController.Instance.State != MatchState.Ended) DamageRpc(amount, attackerId, weapon);
    }

    // Everybody gets the same hits in the same order, so health and score are the same everywhere
    [Rpc(SendTo.ClientsAndHost)]
    void DamageRpc(float amount, ulong attackerId, FixedString32Bytes weapon)
    {
        var attacker = Find(attackerId);
        Combatant.Health.Take(new DamageInfo(amount, attacker != null ? attacker.Combatant : null, weapon.ToString()));
    }

    // ---- Ids

    public static ulong GetId(Combatant combatant) =>
        combatant != null && combatant.TryGetComponent(out NetworkCombatant network) && network.IsSpawned ? network.NetworkObjectId : Nobody;

    public NetworkCombatant Find(ulong id) =>
        id != Nobody && NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(id, out var found) ? found.GetComponent<NetworkCombatant>() : null;
}
