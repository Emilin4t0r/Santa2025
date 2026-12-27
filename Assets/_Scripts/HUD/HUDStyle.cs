using System;
using UnityEngine;

/// <summary>Common look of HUD shapes, texts and bars. Changes show immediately, also while playing.</summary>
[CreateAssetMenu(menuName = "Santa/HUD Style")]
public class HUDStyle : ScriptableObject
{
    [Tooltip("Optional. Line width and glow of that style also affect this one, the colour does not.")]
    [SerializeField] HUDStyle basedOn;
    public Color color = Color.white;
    [Tooltip("Multiplies the thickness of every line.")]
    [Range(0.1f, 4)] public float lineWidth = 1;
    [Tooltip("Multiplies how far the glow reaches.")]
    [Range(0, 4)] public float glowWidth = 1;
    [Tooltip("Multiplies how bright the glow is.")]
    [Range(0, 3)] public float glowStrength = 1;

    public float LineWidth => lineWidth * (basedOn != null ? basedOn.LineWidth : 1);
    public float GlowWidth => glowWidth * (basedOn != null ? basedOn.GlowWidth : 1);
    public float GlowStrength => glowStrength * (basedOn != null ? basedOn.GlowStrength : 1);

    /// <summary>A style or shape was edited, so everything has to be drawn again.</summary>
    public static event Action Changed;

    public static void NotifyChanged() => Changed?.Invoke();

    void OnValidate()
    {
        for (var style = basedOn; style != null; style = style.basedOn)
            if (style == this)
            {
                Debug.LogWarning($"{name} can't be based on itself", this);
                basedOn = null;
                break;
            }
        NotifyChanged();
    }
}
