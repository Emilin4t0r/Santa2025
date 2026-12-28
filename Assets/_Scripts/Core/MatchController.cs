using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum MatchState { Countdown, Running, Ended }

/// <summary>
/// Owns the flow of one match: countdown, clock and ending. Everything else only listens to it.
/// Online, all computers follow the clock of the host, which is in OnlineMatch.
/// </summary>
[DefaultExecutionOrder(-100)]
public class MatchController : MonoBehaviour
{
    public static MatchController Instance { get; private set; }

    [Tooltip("Seconds before aircraft get power. Matches the countdown at the entrance.")]
    [SerializeField] float startDelay = 9.5f;
    [Tooltip("Length of the match in seconds. Online the host chooses it in the lobby.")]
    [SerializeField] float duration = 181f;
    [Tooltip("The screen starts fading this many seconds before the match ends.")]
    [SerializeField] float endFadeTime = 3f;
    [SerializeField] FadeBlack endFade;

    public MatchState State { get; private set; } = MatchState.Countdown;
    public float TimeRemaining { get; private set; }
    /// <summary>False online while somebody is still loading. The countdown waits for them.</summary>
    public bool HasBegun => OnlineMatch.Instance == null || OnlineMatch.Instance.HasBegun;

    public event Action<MatchState> StateChanged;
    /// <summary>Raised when the clock drops below 2 minutes and 1 minute.</summary>
    public event Action<int> MinutesLeft;

    float Duration => OnlineMatch.Instance != null && OnlineMatch.Instance.Duration > 0 ? OnlineMatch.Instance.Duration : duration;

    bool fading;
    int nextMinuteMark;

    void Awake()
    {
        Instance = this;
        TimeRemaining = duration;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    IEnumerator Start()
    {
        yield return WaitForBegin();
        // Whoever began a little late catches up with the others
        float late = OnlineMatch.Instance != null ? OnlineMatch.Instance.Elapsed : 0;
        yield return new WaitForSeconds(startDelay - late);
        nextMinuteMark = Mathf.Min(2, Mathf.CeilToInt(Duration / 60f) - 1);
        SetState(MatchState.Running);
    }

    /// <summary>For everything at the entrance that is timed from the start of the countdown.</summary>
    public static IEnumerator WaitForBegin()
    {
        while (Instance != null && !Instance.HasBegun) yield return null;
    }

    void FixedUpdate()
    {
        if (State == MatchState.Countdown) TimeRemaining = Duration;
        if (State != MatchState.Running) return;

        TimeRemaining = OnlineMatch.Instance != null
            ? Mathf.Clamp(Duration + startDelay - OnlineMatch.Instance.Elapsed, 0f, Duration)
            : Mathf.Max(0f, TimeRemaining - Time.fixedDeltaTime);

        if (nextMinuteMark > 0 && TimeRemaining < nextMinuteMark * 60f)
        {
            MinutesLeft?.Invoke(nextMinuteMark);
            nextMinuteMark--;
        }
        if (TimeRemaining < endFadeTime) StartFade();
        if (TimeRemaining <= 0f) StartCoroutine(EndMatch(0f));
    }

    /// <summary>In single player, losing your aircraft ends the match. Online you get a new one.</summary>
    public void OnPlayerDied(PlayerAircraft player)
    {
        if (OnlineMatch.Instance != null)
        {
            OnlineMatch.Instance.OnPlayerDied(player);
            return;
        }
        Destroy(player.gameObject);
        if (!player.IsLocal || State == MatchState.Ended) return;
        StartFade();
        StartCoroutine(EndMatch(endFadeTime));
    }

    IEnumerator EndMatch(float delay)
    {
        SetState(MatchState.Ended);
        if (OnlineMatch.Instance != null)
        {
            // The host takes everybody back to the lobby together
            OnlineMatch.Instance.Finish();
            yield break;
        }
        GameSession.OnlineResults = null;
        yield return new WaitForSeconds(delay);
        Cursor.lockState = CursorLockMode.None;
        SceneManager.LoadScene(GameScenes.Scoreboard);
    }

    void StartFade()
    {
        if (fading) return;
        fading = true;
        if (endFade) endFade.DoFade();
    }

    void SetState(MatchState state)
    {
        if (State == state) return;
        State = state;
        StateChanged?.Invoke(state);
    }
}
