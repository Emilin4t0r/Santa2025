using System;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

/// <summary>
/// Aircraft of a player in an online match. Its pilot flies it with the same code as in single player and sends what
/// the others need to see: throttle, weapon, trigger and launches. On the other computers it is a copy without a cockpit.
/// </summary>
[RequireComponent(typeof(PlayerAircraft), typeof(NetworkCombatant))]
public class NetworkAircraft : NetworkBehaviour, IPilotInputSource
{
    /// <summary>Characters of the JSON. A test checks that every possible loadout fits.</summary>
    public const int MaxLoadoutLength = 1000;

    [Tooltip("Cockpit, HUD, cameras and radar. Inactive in the prefab, only the pilot gets them.")]
    [SerializeField] GameObject[] cockpitOnly;
    [Tooltip("Inactive in the prefab, only the other players get them.")]
    [SerializeField] GameObject[] outsideOnly;

    struct Controls : INetworkSerializeByMemcpy, IEquatable<Controls>
    {
        /// <summary>0..255</summary>
        public byte throttle;
        public byte weapon;
        /// <summary>The selected guns are firing.</summary>
        public bool firing;

        public bool Equals(Controls other) => throttle == other.throttle && weapon == other.weapon && firing == other.firing;
    }

    readonly NetworkVariable<Controls> controls = new(writePerm: NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<FixedString32Bytes> pilotName = new();
    readonly NetworkVariable<FixedString4096Bytes> loadout = new();
    readonly NetworkVariable<float> startScore = new();

    PlayerAircraft aircraft;
    // Host only, until it is spawned
    string preparedName, preparedLoadout;
    float preparedScore;
    // Copies only
    Combatant threatened;
    bool wasFiring;

    void Awake() => aircraft = GetComponent<PlayerAircraft>();

    /// <summary>Host only, before it is spawned.</summary>
    /// <param name="score">From earlier lives.</param>
    public void Prepare(string playerName, string loadoutJson, float score)
    {
        preparedName = playerName;
        preparedLoadout = loadoutJson;
        preparedScore = score;
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            pilotName.Value = preparedName;
            loadout.Value = preparedLoadout;
            startScore.Value = preparedScore;
        }

        var combatant = aircraft.Combatant;
        combatant.DisplayName = pilotName.Value.ToString();
        aircraft.Input.Source = IsOwner ? new LocalPilotInput() : this;
        aircraft.Initialize(IsOwner, Loadout.FromJson(loadout.Value.ToString()));
        combatant.AddScore(startScore.Value - combatant.Score);
        if (IsServer) combatant.ScoreChanged += score => OnlineMatch.Instance.SetScore(OwnerClientId, score);

        // After Initialize, because the cockpit asks for the weapons as soon as it is there
        foreach (var part in cockpitOnly) Keep(part, IsOwner);
        foreach (var part in outsideOnly) Keep(part, !IsOwner);

        if (!IsOwner) return;
        PlayerDeath.Clear();
        var systems = aircraft.Weapons.Systems;
        for (int i = 0; i < systems.Count; i++)
        {
            byte system = (byte)i;
            systems[i].Launched += (number, target) =>
            {
                if (IsSpawned) LaunchRpc(system, number, NetworkCombatant.GetId(target));
            };
            // Missiles can outlive the aircraft
            systems[i].Exploded += (number, position) =>
            {
                if (this != null && IsSpawned) ExplodeRpc(system, number, position);
            };
        }
    }

    static void Keep(GameObject part, bool keep)
    {
        if (keep) part.SetActive(true);
        else Destroy(part);
    }

    void Update()
    {
        if (!IsSpawned) return;
        if (IsOwner)
        {
            controls.Value = new Controls
            {
                throttle = (byte)Mathf.RoundToInt(aircraft.Controller.thrustPercent * 255),
                weapon = (byte)Mathf.Max(0, aircraft.Weapons.CurrentIndex),
                firing = aircraft.Weapons.Current is Guns { IsFiring: true }
            };
            return;
        }

        aircraft.Controller.thrustPercent = controls.Value.throttle / 255f;
        aircraft.Weapons.SelectSilently(controls.Value.weapon);
        bool firing = controls.Value.firing;
        if (firing && !wasFiring) WarnTarget(aircraft.LockedTarget);
        wasFiring = firing;
    }

    void FixedUpdate()
    {
        if (!IsSpawned) return;
        var self = aircraft.Combatant;
        // AI pilots choose their target. A player hunts whoever is in the bracket. The copies get it from NetworkCombatant.
        if (IsOwner && !self.Health.IsDead) self.Target = aircraft.LockedTarget;

        // A lock shows up as a warning in the cockpit of the target, like the guns of the AI
        var target = self.Target;
        if (threatened == target) return;
        if (threatened != null) threatened.SetGunThreat(self, false);
        threatened = target;
        if (threatened != null) threatened.SetGunThreat(self, true);
    }

    void WarnTarget(Combatant target)
    {
        if (target != null) target.NotifyFiredUpon(aircraft.Combatant);
    }

    /// <summary>What the copy does with its controls. It only needs the trigger, everything else arrives as a result.</summary>
    PilotInputFrame IPilotInputSource.ReadFrame() => new() { FireHeld = IsSpawned && controls.Value.firing };

    [Rpc(SendTo.NotMe, InvokePermission = RpcInvokePermission.Owner)]
    void LaunchRpc(byte system, int number, ulong targetId)
    {
        var found = aircraft.Combatant.GetComponent<NetworkCombatant>().Find(targetId);
        var target = found != null ? found.Combatant : null;
        aircraft.Weapons.Systems[system].LaunchCopy(number, target);
        WarnTarget(target);
    }

    [Rpc(SendTo.NotMe, InvokePermission = RpcInvokePermission.Owner)]
    void ExplodeRpc(byte system, int number, Vector3 position) => aircraft.Weapons.Systems[system].ExplodeCopy(number, position);
}
