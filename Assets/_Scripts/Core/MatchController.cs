using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum MatchState { Countdown, Running, Ended }

/// <summary>
/// Owns the flow of one match: countdown, clock and ending. Everything else only listens to it.
/// </summary>
[DefaultExecutionOrder(-100)]
public class MatchController : MonoBehaviour
{
    public static MatchController Instance { get; private set; }

    [Tooltip("Seconds before aircraft get power. Matches the countdown at the entrance.")]
    [SerializeField] float startDelay = 9.5f;
    [Tooltip("Length of the match in seconds.")]
    [SerializeField] float duration = 181f;
    [Tooltip("The screen starts fading this many seconds before the scoreboard is loaded.")]
    [SerializeField] float endFadeTime = 3f;
    [SerializeField] FadeBlack endFade;

    public MatchState State { get; private set; } = MatchState.Countdown;
    public float TimeRemaining { get; private set; }

    public event Action<MatchState> StateChanged;
    /// <summary>Raised when the clock drops below 2 minutes and 1 minute.</summary>
    public event Action<int> MinutesLeft;

    bool fading;
    int nextMinuteMark;

    void Awake()
    {
        Instance = this;
        TimeRemaining = duration;
        nextMinuteMark = Mathf.Min(2, Mathf.CeilToInt(duration / 60f) - 1);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    IEnumerator Start()
    {
        yield return new WaitForSeconds(startDelay);
        SetState(MatchState.Running);
    }

    void FixedUpdate()
    {
        if (State != MatchState.Running) return;

        TimeRemaining = Mathf.Max(0f, TimeRemaining - Time.fixedDeltaTime);

        if (nextMinuteMark > 0 && TimeRemaining < nextMinuteMark * 60f)
        {
            MinutesLeft?.Invoke(nextMinuteMark);
            nextMinuteMark--;
        }
        if (TimeRemaining < endFadeTime) StartFade();
        if (TimeRemaining <= 0f) StartCoroutine(EndMatch(0f));
    }

    /// <summary>In single player, losing your aircraft ends the match.</summary>
    public void OnPlayerDied(PlayerAircraft player)
    {
        if (!player.IsLocal || State == MatchState.Ended) return;
        StartFade();
        StartCoroutine(EndMatch(endFadeTime));
    }

    IEnumerator EndMatch(float delay)
    {
        SetState(MatchState.Ended);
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
