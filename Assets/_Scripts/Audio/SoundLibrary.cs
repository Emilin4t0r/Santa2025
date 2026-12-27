using System.Collections.Generic;
using UnityEngine;

/// <summary>All sound effects, looked up by clip name. See Sfx for the names used in code.</summary>
public class SoundLibrary : MonoBehaviour
{
    public List<AudioClip> sounds;

    static readonly Dictionary<string, AudioClip> clips = new();

    void Awake()
    {
        clips.Clear();
        foreach (var clip in sounds)
            if (clip != null) clips[clip.name] = clip;
    }

    /// <summary>Returns the clip, or null with a warning.</summary>
    public static AudioClip GetClip(string clipName)
    {
        if (TryGetClip(clipName, out var clip)) return clip;
        Debug.LogWarning($"There is no sound called '{clipName}' in the SoundLibrary.");
        return null;
    }

    public static bool TryGetClip(string clipName, out AudioClip clip) => clips.TryGetValue(clipName ?? "", out clip);
}
