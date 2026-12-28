using UnityEngine;

/// <summary>User settings, stored in PlayerPrefs.</summary>
public static class Settings
{
    const string VolumeKey = "settings.volume";
    const string SensitivityKey = "settings.mouseSensitivity";
    const string FreeLookKey = "settings.freeLookSensitivity";
    const string RollKey = "settings.useADForRoll";
    const string TooltipsKey = "settings.showTooltips";
    const string GraphicsKey = "settings.graphicsPreset";

    const string PlayerNameKey = "settings.playerName";

    /// <summary>Shown to other players online.</summary>
    public static string PlayerName
    {
        get => PlayerPrefs.GetString(PlayerNameKey, "SANTA");
        set => PlayerPrefs.SetString(PlayerNameKey, value);
    }

    /// <summary>0..1</summary>
    public static float AudioVolume
    {
        get => PlayerPrefs.GetFloat(VolumeKey, 1f);
        set => PlayerPrefs.SetFloat(VolumeKey, value);
    }

    public static float MouseSensitivity
    {
        get => PlayerPrefs.GetFloat(SensitivityKey, 0.5f);
        set => PlayerPrefs.SetFloat(SensitivityKey, value);
    }

    /// <summary>Of looking around with C.</summary>
    public static float FreeLookSensitivity
    {
        get => PlayerPrefs.GetFloat(FreeLookKey, 0.4f);
        set => PlayerPrefs.SetFloat(FreeLookKey, value);
    }

    /// <summary>True: A/D rolls and the mouse yaws. False: the other way around.</summary>
    public static bool UseADForRoll
    {
        get => PlayerPrefs.GetInt(RollKey, 1) == 1;
        set => PlayerPrefs.SetInt(RollKey, value ? 1 : 0);
    }

    public static bool ShowTooltips
    {
        get => PlayerPrefs.GetInt(TooltipsKey, 1) == 1;
        set => PlayerPrefs.SetInt(TooltipsKey, value ? 1 : 0);
    }

    /// <summary>Index into GraphicsSettings.presets, or -1 if the user never chose one.</summary>
    public static int GraphicsPreset
    {
        get => PlayerPrefs.GetInt(GraphicsKey, -1);
        set => PlayerPrefs.SetInt(GraphicsKey, value);
    }
}
