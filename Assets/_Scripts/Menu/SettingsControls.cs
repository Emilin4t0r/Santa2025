using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Settings window, used in the menu and while paused.</summary>
public class SettingsControls : MonoBehaviour
{
    public TextMeshProUGUI volValueText, sensValueText, freeLookValueText;
    public Slider volSlider, sensSlider, freeLookSlider;
    public Toggle toggleTT, toggleADRoll, toggleADYaw;

    void Awake()
    {
        toggleADRoll.onValueChanged.AddListener(on => { if (on) Settings.UseADForRoll = true; });
        toggleADYaw.onValueChanged.AddListener(on => { if (on) Settings.UseADForRoll = false; });
    }

    void OnEnable()
    {
        // Without events, because the toggles would overwrite each other's setting
        volSlider.SetValueWithoutNotify(Settings.AudioVolume);
        sensSlider.SetValueWithoutNotify(Settings.MouseSensitivity);
        volValueText.text = ToPercent(Settings.AudioVolume);
        sensValueText.text = ToPercent(Settings.MouseSensitivity);
        freeLookSlider.SetValueWithoutNotify(Settings.FreeLookSensitivity);
        freeLookValueText.text = ToPercent(Settings.FreeLookSensitivity);
        toggleTT.SetIsOnWithoutNotify(Settings.ShowTooltips);
        toggleADRoll.SetIsOnWithoutNotify(Settings.UseADForRoll);
        toggleADYaw.SetIsOnWithoutNotify(!Settings.UseADForRoll);
    }

    void OnDisable() => PlayerPrefs.Save();

    public void SetMixerVol(float volume)
    {
        Settings.AudioVolume = volume;
        volValueText.text = ToPercent(volume);
        if (GameServices.Instance != null) GameServices.Instance.ApplyVolume(volume);
    }

    public void SetSensitivity(float sensitivity)
    {
        Settings.MouseSensitivity = sensitivity;
        sensValueText.text = ToPercent(sensitivity);
    }

    public void SetFreeLookSensitivity(float sensitivity)
    {
        Settings.FreeLookSensitivity = sensitivity;
        freeLookValueText.text = ToPercent(sensitivity);
    }

    public void SetTooltipsVisible(bool visible) => Settings.ShowTooltips = visible;

    static string ToPercent(float value) => (value * 100).ToString("0") + "%";
}
