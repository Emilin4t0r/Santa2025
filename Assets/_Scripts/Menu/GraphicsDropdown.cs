using TMPro;
using UnityEngine;

public class GraphicsDropdown : MonoBehaviour
{
    void Start()
    {
        var dropdown = GetComponent<TMP_Dropdown>();
        if (Settings.GraphicsPreset >= 0) dropdown.SetValueWithoutNotify(Settings.GraphicsPreset);
        dropdown.onValueChanged.AddListener(Select);
    }

    void Select(int preset)
    {
        Settings.GraphicsPreset = preset;
        if (GraphicsSettings.Instance != null) GraphicsSettings.Instance.ApplyPreset(preset);
    }
}
