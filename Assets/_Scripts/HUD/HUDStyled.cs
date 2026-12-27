using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Gives a text or bar on the HUD the colour of a style, and texts also its line width and glow.
/// The alpha stays free for scripts. Shapes don't need this, they have their own style.
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(Graphic))]
public class HUDStyled : MonoBehaviour, IMaterialModifier
{
    // What the shapes look like with the same style
    const float WidthToDilate = 0.6f, MaxDilate = 0.8f;
    const float GlowReach = 0.6f, GlowBrightness = 0.4f;

    [SerializeField] HUDStyle style;

    /// <summary>Texts with the same style share their material.</summary>
    static readonly Dictionary<(Material source, HUDStyle style), Material> materials = new();

    Graphic graphic;

    void OnEnable()
    {
        graphic = GetComponent<Graphic>();
        HUDStyle.Changed += Apply;
        Apply();
    }

    void OnDisable()
    {
        HUDStyle.Changed -= Apply;
        graphic.SetMaterialDirty();
    }

    void Apply()
    {
        if (style == null) return;
        var color = style.color;
        color.a = graphic.color.a;
        graphic.color = color;
        if (graphic is TMP_Text) graphic.SetMaterialDirty();
    }

    /// <summary>Called by the text whenever it needs its material, after masks have changed it.</summary>
    public Material GetModifiedMaterial(Material source)
    {
        if (!isActiveAndEnabled || style == null || graphic is not TMP_Text) return source;

        if (!materials.TryGetValue((source, style), out var material) || material == null)
        {
            RemoveUnused();
            material = new Material(source) { name = $"{source.name} ({style.name})", hideFlags = HideFlags.HideAndDontSave };
            materials[(source, style)] = material;
        }

        // The underlay is a blurred copy behind the letters. The real glow would also brighten the letters themselves
        float reach = Mathf.Clamp01(GlowReach * style.GlowWidth);
        var glow = style.color;
        glow.a = Mathf.Clamp01(GlowBrightness * style.GlowStrength);
        material.SetFloat(ShaderUtilities.ID_FaceDilate, Mathf.Clamp((style.LineWidth - 1) * WidthToDilate, -MaxDilate, MaxDilate));
        material.SetColor(ShaderUtilities.ID_UnderlayColor, glow);
        material.SetFloat(ShaderUtilities.ID_UnderlayDilate, reach);
        material.SetFloat(ShaderUtilities.ID_UnderlaySoftness, reach);
        if (reach > 0 && glow.a > 0) material.EnableKeyword(ShaderUtilities.Keyword_Underlay);
        else material.DisableKeyword(ShaderUtilities.Keyword_Underlay);
        ShaderUtilities.UpdateShaderRatios(material);
        return material;
    }

    /// <summary>Masks destroy their materials when a scene is unloaded, which leaves our copies behind.</summary>
    static void RemoveUnused()
    {
        var unused = new List<(Material, HUDStyle)>();
        foreach (var pair in materials)
            if (pair.Key.source == null || pair.Key.style == null || pair.Value == null) unused.Add(pair.Key);
        foreach (var key in unused)
        {
            if (materials[key] != null) DestroyImmediate(materials[key]);
            materials.Remove(key);
        }
    }
}
