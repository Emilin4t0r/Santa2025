using UnityEngine;

/// <summary>
/// Plain data that has to survive scene loads. Nothing in here may be a scene object:
/// that is what makes it safe to load any scene on its own, and possible to send over a network.
/// </summary>
public static class GameSession
{
    public const int MinMatchMinutes = 1, MaxMatchMinutes = 30, DefaultMatchMinutes = 3;

    /// <summary>What the local player picked in the menu. Null until a loadout has been confirmed.</summary>
    public static Loadout Loadout { get; set; }

    /// <summary>Score of the local player in the current or most recently finished match.</summary>
    public static float LastScore { get; set; }

    /// <summary>How the other players see the local one.</summary>
    public static string PlayerName
    {
        get => Settings.PlayerName;
        set => Settings.PlayerName = value;
    }

    /// <summary>Whether AI aircraft take part in online matches. Only the one of the host counts.</summary>
    public static bool AIEnemies { get; set; } = true;

    /// <summary>Length of online matches. Only the one of the host counts.</summary>
    public static int MatchMinutes
    {
        get => matchMinutes;
        set => matchMinutes = Mathf.Clamp(value, MinMatchMinutes, MaxMatchMinutes);
    }
    static int matchMinutes = DefaultMatchMinutes;

    /// <summary>Final ranking of the most recent online match, best first. Null after a single player match and in a new lobby.</summary>
    public static PlayerResult[] OnlineResults { get; set; }

    /// <summary>True once the intro has been seen, so returning to the menu skips it. InsertCoin.skipIntro turns it off completely.</summary>
    public static bool SkipIntro { get; set; }

    /// <summary>True while the local pause menu is open.</summary>
    public static bool IsPaused { get; set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        Loadout = null;
        LastScore = 0;
        OnlineResults = null;
        AIEnemies = true;
        MatchMinutes = DefaultMatchMinutes;
        SkipIntro = false;
        IsPaused = false;
    }
}
