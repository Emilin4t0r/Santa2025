using UnityEngine;

/// <summary>Scene names, in one place. Must match the Build Settings list.</summary>
public static class GameScenes
{
    public const string Intro = "Intro";
    public const string MainMenu = "MainMenu";
    public const string LoadingScreen = "LoadingScreen";
    public const string Gameplay = "Gameplay";
    public const string Scoreboard = "Scoreboard";
}

public static class GameTags
{
    public const string Ground = "Ground";
    public const string AmmoGiftSpawner = "AmmoGiftSpawner";
}

public static class GameLayers
{
    public static int GroundMask => 1 << LayerMask.NameToLayer("Ground");
    public static int ArenaMask => 1 << LayerMask.NameToLayer("Arena");
}
