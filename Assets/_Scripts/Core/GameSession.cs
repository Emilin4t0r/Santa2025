using UnityEngine;

/// <summary>
/// Plain data that has to survive scene loads. Nothing in here may be a scene object:
/// that is what makes it safe to load any scene on its own, and possible to send over a network.
/// </summary>
public static class GameSession
{
    /// <summary>What the local player picked in the menu. Null until a loadout has been confirmed.</summary>
    public static Loadout Loadout { get; set; }

    /// <summary>Score of the local player in the current or most recently finished match.</summary>
    public static float LastScore { get; set; }

    /// <summary>True once the intro has been seen, so returning to the menu skips it.</summary>
    public static bool SkipIntro { get; set; }

    /// <summary>True while the local pause menu is open.</summary>
    public static bool IsPaused { get; set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        Loadout = null;
        LastScore = 0;
        SkipIntro = false;
        IsPaused = false;
    }
}
