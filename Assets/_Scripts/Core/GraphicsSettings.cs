using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>Applies one of the graphics presets to the render pipeline.</summary>
public class GraphicsSettings : MonoBehaviour
{
    const float ShadowDistance = 100f;

    public static GraphicsSettings Instance { get; private set; }

    public UniversalRenderPipelineAsset urpAsset;
    public GraphicsPreset[] presets;

    string originalAsset;
    int originalMipmapLimit;

    void Awake()
    {
        Instance = this;
        originalAsset = JsonUtility.ToJson(urpAsset);
        originalMipmapLimit = QualitySettings.globalTextureMipmapLimit;
        if (Settings.GraphicsPreset >= 0) ApplyPreset(Settings.GraphicsPreset);
    }

#if UNITY_EDITOR
    // In the editor the asset is the file in the project, so playing would change the project
    void OnDestroy()
    {
        JsonUtility.FromJsonOverwrite(originalAsset, urpAsset);
        QualitySettings.globalTextureMipmapLimit = originalMipmapLimit;
    }
#endif

    public void ApplyPreset(int index)
    {
        if (index < 0 || index >= presets.Length) return;
        var preset = presets[index];

        urpAsset.renderScale = preset.renderScale;
        urpAsset.msaaSampleCount = preset.antiAliasing;
        QualitySettings.globalTextureMipmapLimit = preset.textureQuality;

        urpAsset.shadowDistance = preset.shadows ? ShadowDistance : 0f;
        urpAsset.shadowCascadeCount = preset.shadows ? Mathf.Clamp(preset.cascadeCount, 1, 4) : 1;
        if (preset.shadows) urpAsset.mainLightShadowmapResolution = (int)preset.shadowResolution;
    }
}
