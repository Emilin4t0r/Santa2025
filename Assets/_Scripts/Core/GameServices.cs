using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// Root of the Resources/GameServices prefab: audio, graphics settings and the cursor.
/// Created automatically before the first scene loads, so every scene can be played directly in the editor.
/// </summary>
public class GameServices : MonoBehaviour
{
    const string ResourcePath = "GameServices";
    const string VolumeParameter = "AudioVol";
    const float SilentDecibels = -80f;

    public static GameServices Instance { get; private set; }

    [SerializeField] AudioMixer mixer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Bootstrap()
    {
        var prefab = Resources.Load<GameServices>(ResourcePath);
        if (prefab == null)
        {
            Debug.LogError($"Resources/{ResourcePath}.prefab is missing: there will be no sound or saved settings.");
            return;
        }
        Instance = Instantiate(prefab);
        Instance.name = prefab.name;
        DontDestroyOnLoad(Instance.gameObject);
    }

    void Start()
    {
        // AudioMixer.SetFloat has no effect during Awake
        ApplyVolume(Settings.AudioVolume);
    }

    /// <param name="volume">Linear volume, 0..1.</param>
    public void ApplyVolume(float volume)
    {
        float decibels = volume <= 0.0001f ? SilentDecibels : Mathf.Log10(volume) * 20f;
        mixer.SetFloat(VolumeParameter, decibels);
    }
}
