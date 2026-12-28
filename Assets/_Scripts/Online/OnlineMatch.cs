using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// Everything about a match that only exists online: who takes part, their aircraft and new lives, one clock for all,
/// and the result. The host decides all of it. In single player Instance is null and this does nothing.
/// </summary>
[DefaultExecutionOrder(-1000)]
public class OnlineMatch : NetworkBehaviour
{
    // Time for the first message to reach everybody, so that all countdowns begin together
    const double BeginDelay = 1;
    const float NoRespawnBeforeEnd = 5f;
    const float ResultsDelay = 1f;

    /// <summary>Null in single player.</summary>
    public static OnlineMatch Instance { get; private set; }

    [Header("Scene")]
    [Tooltip("Single player objects. Online they are replaced by networked ones, which start in the same places.")]
    [SerializeField] GameObject[] offlineOnly;
    [SerializeField] Transform aircraftStart;
    [SerializeField] Transform[] enemyStarts;
    [Tooltip("Every player gets their own copy.")]
    [SerializeField] GameObject entrance;
    [Tooltip("From one entrance to the next, in metres.")]
    [SerializeField] Vector3 entranceSpacing = new(-60, 0, 0);
    [SerializeField] AmmoCartSpawner carts;

    [Header("Prefabs")]
    [SerializeField] NetworkAircraft aircraftPrefab;
    [SerializeField] NetworkEnemy enemyPrefab;

    [Header("Rules")]
    [Tooltip("Seconds until somebody who was shot down gets a new aircraft.")]
    [SerializeField] float respawnTime = 5f;
    [Tooltip("The match begins without players who take longer than this to load, in seconds. They can still join in.")]
    [SerializeField] float loadingTimeout = 45f;

    class Pilot
    {
        public PlayerResult result;
        public string loadout;
        public int slot;
    }

    /// <summary>In time of the host. 0 until everybody has loaded.</summary>
    readonly NetworkVariable<double> beginsAt = new();

    readonly NetworkVariable<float> duration = new();

    // Host only
    readonly Dictionary<ulong, Pilot> pilots = new();
    int nextGift;

    readonly Dictionary<int, Gift> gifts = new();
    Pose aircraftPose;
    Pose[] enemyPoses;
    float elapsed;

    public bool HasBegun => IsSpawned && beginsAt.Value > 0 && NetworkManager.ServerTime.Time >= beginsAt.Value;

    /// <summary>Length of the match in seconds, as chosen by the host. 0 until it is known.</summary>
    public float Duration => duration.Value;

    /// <summary>Seconds since the countdown began, the same for everybody.</summary>
    public float Elapsed
    {
        get
        {
            // Stays where it was after the connection is lost
            if (IsSpawned && beginsAt.Value > 0) elapsed = (float)(NetworkManager.ServerTime.Time - beginsAt.Value);
            return elapsed;
        }
    }

    void Awake()
    {
        if (!OnlineSession.IsActive) return;
        Instance = this;
        // Nobody should see it when they return to the lobby
        GameSession.SkipIntro = true;

        aircraftPose = new Pose(aircraftStart.position, aircraftStart.rotation);
        enemyPoses = enemyStarts.Select(t => new Pose(t.position, t.rotation)).ToArray();
        // This runs before their Awake, which inactive objects never get
        foreach (var thing in offlineOnly)
        {
            thing.SetActive(false);
            Destroy(thing);
        }
        for (int i = 1; i < OnlineSession.MaxPlayers; i++)
            Instantiate(entrance, entrance.transform.position + entranceSpacing * i, entrance.transform.rotation);
    }

    public override void OnDestroy()
    {
        if (Instance == this) Instance = null;
        base.OnDestroy();
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            // One more second, so that the clock starts with the full minutes
            duration.Value = GameSession.MatchMinutes * 60 + 1;
            NetworkManager.OnClientDisconnectCallback += OnPlayerLeft;
            StartCoroutine(BeginAfterTimeout());
        }
        StartCoroutine(ReportReady());
    }

    // The host gets here before the others are even told to load this scene. An aircraft spawned now would reach them
    // while they are still in the menu, and be destroyed together with it. One frame later they know, and keep it.
    IEnumerator ReportReady()
    {
        yield return null;
        if (IsSpawned) ReadyRpc(GameSession.PlayerName, GameSession.Loadout != null ? GameSession.Loadout.ToJson() : "");
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer && NetworkManager != null) NetworkManager.OnClientDisconnectCallback -= OnPlayerLeft;
    }

    // ---- Beginning

    /// <summary>Somebody has loaded the scene.</summary>
    [Rpc(SendTo.Server)]
    void ReadyRpc(string playerName, string loadout, RpcParams rpc = default)
    {
        ulong id = rpc.Receive.SenderClientId;
        if (pilots.ContainsKey(id)) return;

        int slot = 0;
        while (pilots.Values.Any(p => p.slot == slot)) slot++;
        pilots[id] = new Pilot
        {
            result = new PlayerResult { clientId = id, name = OnlineSession.CleanName(playerName) },
            loadout = CheckLoadout(loadout),
            slot = slot
        };
        SpawnAircraft(id);
        BeginIfReady();
    }

    /// <summary>It is passed on to everybody, so something broken must not get any further than this.</summary>
    static string CheckLoadout(string json)
    {
        try
        {
            string clean = Loadout.FromJson(json)?.ToJson() ?? "";
            return clean.Length <= NetworkAircraft.MaxLoadoutLength ? clean : "";
        }
        catch (ArgumentException)
        {
            return "";
        }
    }

    void BeginIfReady()
    {
        if (beginsAt.Value > 0) return;
        foreach (ulong id in NetworkManager.ConnectedClientsIds)
            if (!pilots.ContainsKey(id)) return;
        Begin();
    }

    IEnumerator BeginAfterTimeout()
    {
        yield return new WaitForSeconds(loadingTimeout);
        if (beginsAt.Value <= 0) Begin();
    }

    void Begin()
    {
        beginsAt.Value = NetworkManager.ServerTime.Time + BeginDelay;
        if (!GameSession.AIEnemies) return;
        foreach (var pose in enemyPoses)
            Instantiate(enemyPrefab, pose.position, pose.rotation).NetworkObject.Spawn(destroyWithScene: true);
    }

    void OnPlayerLeft(ulong id)
    {
        if (pilots.TryGetValue(id, out var pilot))
        {
            pilots.Remove(id);
            NotifyRpc($"- {pilot.result.name} left -");
        }
        // Everybody else may have been waiting for them. The list still contains them during this event.
        StartCoroutine(BeginNextFrame());
    }

    IEnumerator BeginNextFrame()
    {
        yield return null;
        BeginIfReady();
    }

    // ---- Lives

    void SpawnAircraft(ulong id)
    {
        var pilot = pilots[id];
        var aircraft = Instantiate(aircraftPrefab, aircraftPose.position + entranceSpacing * pilot.slot, aircraftPose.rotation);
        aircraft.Prepare(pilot.result.name.ToString(), pilot.loadout, pilot.result.score);
        aircraft.NetworkObject.SpawnAsPlayerObject(id, destroyWithScene: true);
    }

    /// <summary>Runs on every computer. The host replaces the aircraft.</summary>
    public void OnPlayerDied(PlayerAircraft player)
    {
        if (IsServer) StartCoroutine(Replace(player.GetComponent<NetworkObject>()));
    }

    IEnumerator Replace(NetworkObject aircraft)
    {
        ulong id = aircraft.OwnerClientId;
        // Not in the middle of the message that reported the hit
        yield return null;
        if (aircraft != null && aircraft.IsSpawned) aircraft.Despawn();

        yield return new WaitForSeconds(respawnTime);
        var match = MatchController.Instance;
        if (pilots.ContainsKey(id) && match.State == MatchState.Running && match.TimeRemaining > NoRespawnBeforeEnd)
            SpawnAircraft(id);
    }

    /// <summary>Host only.</summary>
    public void SetScore(ulong id, float score)
    {
        if (pilots.TryGetValue(id, out var pilot)) pilot.result.score = score;
    }

    /// <summary>Runs on every computer, for players and AI.</summary>
    public void OnShotDown(NetworkCombatant victim, NetworkCombatant attacker, string weapon)
    {
        if (!victim.IsPlayer && (attacker == null || !attacker.IsPlayer)) return;
        if (victim.IsPlayer && victim.IsOwner) Notifications.ShowOwnDeath(attacker != null ? attacker.Combatant : null, weapon);
        else Notifications.Show(attacker != null
            ? $"- {attacker.Name} shot down {victim.Name} -"
            : $"- {victim.Name} crashed -");

        if (!IsServer) return;
        if (victim.IsPlayer && pilots.TryGetValue(victim.OwnerClientId, out var loser)) loser.result.deaths++;
        if (attacker != null && attacker.IsPlayer && attacker != victim && pilots.TryGetValue(attacker.OwnerClientId, out var winner)) winner.result.kills++;
    }

    [Rpc(SendTo.ClientsAndHost)]
    void NotifyRpc(string message) => Notifications.Show(message);

    // ---- Gifts

    /// <summary>Host only. The cart flies the same way on every computer, so only its direction is sent.</summary>
    public void SendCart(float direction) => CartRpc(nextGift++, direction);

    [Rpc(SendTo.ClientsAndHost)]
    void CartRpc(int number, float direction)
    {
        var gift = carts.Spawn(direction);
        gift.Number = number;
        gifts[number] = gift;
    }

    /// <summary>The local player flew into a gift or shot it.</summary>
    public void RequestGift(Gift gift, PlayerAircraft player) =>
        RequestGiftRpc(gift.Number, player.GetComponent<NetworkObject>());

    [Rpc(SendTo.Server)]
    void RequestGiftRpc(int number, NetworkObjectReference player, RpcParams rpc = default)
    {
        if (!player.TryGet(out var aircraft) || aircraft.OwnerClientId != rpc.Receive.SenderClientId) return;
        // Whoever was first gets it
        if (gifts.ContainsKey(number)) CollectRpc(number, player);
    }

    [Rpc(SendTo.ClientsAndHost)]
    void CollectRpc(int number, NetworkObjectReference player)
    {
        if (!gifts.Remove(number, out var gift)) return;
        var aircraft = player.TryGet(out var networkObject) ? networkObject.GetComponent<PlayerAircraft>() : null;
        if (gift != null) gift.Collect(aircraft);
        else if (aircraft != null) Gift.Rearm(aircraft);
    }

    // ---- End

    /// <summary>Called on every computer when the clock runs out. The host takes everybody back to the lobby.</summary>
    public void Finish()
    {
        if (IsServer) StartCoroutine(SendResults());
    }

    IEnumerator SendResults()
    {
        ResultsRpc(pilots.Values.Select(p => p.result).OrderByDescending(r => r.score).ToArray());
        yield return new WaitForSeconds(ResultsDelay);
        OnlineSession.ReturnToLobby();
    }

    [Rpc(SendTo.ClientsAndHost)]
    void ResultsRpc(PlayerResult[] results)
    {
        GameSession.OnlineResults = results;
        Cursor.lockState = CursorLockMode.None;
    }
}
