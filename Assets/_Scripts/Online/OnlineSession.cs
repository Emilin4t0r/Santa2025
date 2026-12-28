using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// The lobby and the connection. One player hosts, the others join with a code, and Unity Relay carries everything
/// between them, so nobody has to open ports. Lives in Resources/OnlineSession.prefab together with the
/// NetworkManager, and is only created once somebody plays online. See OnlineMatch for the match itself.
/// </summary>
[RequireComponent(typeof(NetworkManager))]
public class OnlineSession : MonoBehaviour
{
    /// <summary>The host and up to 3 others.</summary>
    public const int MaxPlayers = 4;
    public const int MaxNameLength = 12;

    const string ResourcePath = "OnlineSession";
    const string NameProperty = "name";
    const string AIProperty = "ai", MinutesProperty = "minutes";
    const string On = "1", Off = "0";
    const string ProfileArgument = "-profile";
    // The lobby service refuses more than one change per second
    const float ShareRulesDelay = 1f;

    static OnlineSession instance;

    NetworkManager network;
    ISession session;
    bool leaving;
    Coroutine sharingRules;

    /// <summary>True from the moment the connection is made, in the lobby and during matches.</summary>
    public static bool IsActive => instance != null && instance.network.IsListening && !instance.leaving;
    public static bool IsHost => IsActive && instance.network.IsServer;
    /// <summary>True while creating or joining a lobby.</summary>
    public static bool IsBusy { get; private set; }
    /// <summary>What the others type in to join.</summary>
    public static string Code => instance != null && instance.session != null ? instance.session.Code : "";
    /// <summary>Whether AI aircraft take part in the next match. The host decides with SetAIEnemies.</summary>
    public static bool AIEnemies
    {
        get
        {
            if (IsHost || instance == null || instance.session == null) return GameSession.AIEnemies;
            return !instance.session.Properties.TryGetValue(AIProperty, out var property) || property.Value != Off;
        }
    }
    /// <summary>Length of the next match. The host decides with SetMatchMinutes.</summary>
    public static int MatchMinutes
    {
        get
        {
            if (IsHost || instance == null || instance.session == null) return GameSession.MatchMinutes;
            return instance.session.Properties.TryGetValue(MinutesProperty, out var property) && int.TryParse(property.Value, out int minutes)
                ? minutes : GameSession.DefaultMatchMinutes;
        }
    }
    /// <summary>Why the last attempt failed or the last session ended. Null if there is nothing to tell.</summary>
    public static string Notice { get; private set; }

    /// <summary>Anything above has changed, or somebody joined or left.</summary>
    public static event Action Changed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        instance = null;
        IsBusy = false;
        Notice = null;
        Changed = null;
    }

    /// <summary>Names of everybody in the lobby, the host first.</summary>
    public static List<string> GetPlayerNames()
    {
        var names = new List<string>();
        if (instance == null || instance.session == null) return names;
        var session = instance.session;
        foreach (var player in session.Players.OrderBy(p => p.Id == session.Host ? 0 : 1))
            names.Add(player.Properties.TryGetValue(NameProperty, out var property) ? CleanName(property.Value) : "SANTA");
        return names;
    }

    /// <summary>Other players see this in formatted texts, so it must not contain any formatting.</summary>
    public static string CleanName(string name)
    {
        name = new string((name ?? "").Where(c => c >= ' ' && c < 127 && c != '<' && c != '>').ToArray()).Trim().ToUpperInvariant();
        if (name.Length > MaxNameLength) name = name.Substring(0, MaxNameLength).Trim();
        return name.Length > 0 ? name : "SANTA";
    }

    public static Task HostAsync() => ConnectAsync(async () =>
    {
        var options = new SessionOptions
        {
            Name = "Santa Sled Games",
            MaxPlayers = MaxPlayers,
            // Only reachable with the code
            IsPrivate = true,
            SessionProperties = GetRules(),
            PlayerProperties = GetPlayerProperties()
        }.WithRelayNetwork();
        return await MultiplayerService.Instance.CreateSessionAsync(options);
    });

    public static Task JoinAsync(string code) => ConnectAsync(() =>
        MultiplayerService.Instance.JoinSessionByCodeAsync(code.Trim().ToUpperInvariant(),
            new JoinSessionOptions { PlayerProperties = GetPlayerProperties() }));

    static Dictionary<string, PlayerProperty> GetPlayerProperties() =>
        new() { [NameProperty] = new PlayerProperty(CleanName(GameSession.PlayerName)) };

    /// <summary>What the host has chosen, for the lobbies of the others.</summary>
    static Dictionary<string, SessionProperty> GetRules() => new()
    {
        [AIProperty] = new SessionProperty(GameSession.AIEnemies ? On : Off),
        [MinutesProperty] = new SessionProperty(GameSession.MatchMinutes.ToString())
    };

    static async Task ConnectAsync(Func<Task<ISession>> connect)
    {
        if (IsBusy || IsActive) return;
        IsBusy = true;
        Notice = null;
        Changed?.Invoke();
        Ensure();
        var self = instance;
        try
        {
            await SignInAsync();
            var session = await connect();
            // Play mode or the game may have ended in the meantime
            if (self == null) return;
            self.Attach(session);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Online: {e}");
            Notice = Explain(e);
        }
        IsBusy = false;
        Changed?.Invoke();
    }

    static async Task SignInAsync()
    {
        if (UnityServices.State != ServicesInitializationState.Initialized)
        {
            var options = new InitializationOptions();
            // Two copies of the game on one computer are the same player, unless one is started with: -profile second
            string[] arguments = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(arguments, ProfileArgument);
            if (index >= 0 && index + 1 < arguments.Length) options.SetProfile(arguments[index + 1]);
            await UnityServices.InitializeAsync(options);
        }
        if (!AuthenticationService.Instance.IsSignedIn)
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
    }

    static string Explain(Exception e)
    {
        if (string.IsNullOrEmpty(Application.cloudProjectId)) return "This build is not linked to Unity Cloud.";
        if (Application.internetReachability == NetworkReachability.NotReachable) return "No internet connection.";
        if (e is SessionException { Error: SessionError.SessionNotFound or SessionError.InvalidSessionIdentifier or SessionError.InvalidParameter })
            return "There is no lobby with this code.";
        if (e is SessionException { Error: SessionError.RateLimitExceeded }) return "Too many attempts. Wait a few seconds.";
        if (e.Message.IndexOf("full", StringComparison.OrdinalIgnoreCase) >= 0) return "This lobby is full.";
        if (e.Message.IndexOf("locked", StringComparison.OrdinalIgnoreCase) >= 0) return "This match has already started.";
        return "Could not connect: " + e.Message;
    }

    static void Ensure()
    {
        if (instance == null) instance = Instantiate(Resources.Load<OnlineSession>(ResourcePath));
    }

    void Awake()
    {
        network = GetComponent<NetworkManager>();
        network.ConnectionApprovalCallback = Approve;
        network.OnClientStopped += OnStopped;
    }

    void OnDestroy()
    {
        if (network != null) network.OnClientStopped -= OnStopped;
        if (instance == this) instance = null;
    }

    // The lobby is locked during a match, but somebody could have been on their way in
    void Approve(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
    {
        bool isHost = request.ClientNetworkId == NetworkManager.ServerClientId;
        response.Approved = isHost || (network.ConnectedClientsIds.Count < MaxPlayers && SceneManager.GetActiveScene().name == GameScenes.MainMenu);
        response.CreatePlayerObject = false;
        if (!response.Approved) response.Reason = "This match has already started.";
    }

    void Attach(ISession newSession)
    {
        session = newSession;
        GameSession.OnlineResults = null;
        session.Changed += RaiseChanged;
        session.RemovedFromSession += OnSessionEnded;
        session.Deleted += OnSessionEnded;
    }

    static void RaiseChanged() => Changed?.Invoke();

    void OnSessionEnded() => LeaveBecause("The lobby was closed.");

    void OnStopped(bool wasHost)
    {
        // While connecting, ConnectAsync reports what went wrong
        if (!IsBusy) LeaveBecause("The connection to the host was lost.");
    }

    void LeaveBecause(string reason)
    {
        if (leaving || Application.exitCancellationToken.IsCancellationRequested) return;
        _ = LeaveAsync(reason);
    }

    /// <summary>Back to the menu. If the host leaves, the session ends for everybody.</summary>
    public static void Leave()
    {
        if (instance != null && !instance.leaving) _ = instance.LeaveAsync(null);
    }

    async Task LeaveAsync(string reason)
    {
        leaving = true;
        Notice = reason;
        var ended = session;
        session = null;
        if (ended != null)
        {
            ended.Changed -= RaiseChanged;
            ended.RemovedFromSession -= OnSessionEnded;
            ended.Deleted -= OnSessionEnded;
        }

        // First everything on this computer, so that nobody waits for the internet
        if (network.IsListening) network.Shutdown();
        while (network != null && network.ShutdownInProgress) await Task.Yield();
        if (this == null) return;
        GameSession.SkipIntro = true;
        if (SceneManager.GetActiveScene().name != GameScenes.MainMenu) SceneManager.LoadScene(GameScenes.MainMenu);

        try
        {
            if (ended != null && ended.IsHost) await ended.AsHost().DeleteAsync();
            else if (ended != null) await ended.LeaveAsync();
        }
        catch (Exception e)
        {
            // It may be gone already, and otherwise it expires by itself
            Debug.Log($"Online: could not leave properly: {e.Message}");
        }
        leaving = false;
        Changed?.Invoke();
    }

    /// <summary>Host only: takes everybody into a match, with the weapons they have chosen by now.</summary>
    public static void StartMatch()
    {
        if (!IsHost) return;
        instance.SetLocked(true);
        instance.network.SceneManager.LoadScene(GameScenes.Gameplay, LoadSceneMode.Single);
    }

    /// <summary>Host only: takes everybody back to the lobby, for example for another match.</summary>
    public static void ReturnToLobby()
    {
        if (!IsHost) return;
        instance.network.SceneManager.LoadScene(GameScenes.MainMenu, LoadSceneMode.Single);
        instance.SetLocked(false);
    }

    /// <summary>Host only. The others see it in their lobby.</summary>
    public static void SetAIEnemies(bool on)
    {
        if (!IsHost) return;
        GameSession.AIEnemies = on;
        instance.RulesChanged();
    }

    /// <summary>Host only. The others see it in their lobby.</summary>
    public static void SetMatchMinutes(int minutes)
    {
        if (!IsHost) return;
        GameSession.MatchMinutes = minutes;
        instance.RulesChanged();
    }

    void RulesChanged()
    {
        Changed?.Invoke();
        if (sharingRules != null) StopCoroutine(sharingRules);
        sharingRules = StartCoroutine(ShareRulesSoon());
    }

    // Together, after the last of several clicks
    IEnumerator ShareRulesSoon()
    {
        yield return new WaitForSecondsRealtime(ShareRulesDelay);
        sharingRules = null;
        ShareRules();
    }

    async void ShareRules()
    {
        if (session == null || !session.IsHost) return;
        try
        {
            var host = session.AsHost();
            foreach (var rule in GetRules()) host.SetProperty(rule.Key, rule.Value);
            await host.SavePropertiesAsync();
        }
        catch (Exception e)
        {
            // Only the others see the old rules. The match uses those of the host
            Debug.LogWarning($"Online: could not tell the others about the rules: {e.Message}");
        }
    }

    async void SetLocked(bool locked)
    {
        if (session == null || !session.IsHost) return;
        try
        {
            var host = session.AsHost();
            host.IsLocked = locked;
            await host.SavePropertiesAsync();
        }
        catch (Exception e)
        {
            // Not serious: Approve keeps everybody out as well
            Debug.LogWarning($"Online: could not {(locked ? "lock" : "unlock")} the lobby: {e.Message}");
        }
    }
}
