using System.Collections;
using UnityEngine;

/// <summary>Plays sounds that follow an object, or that loop until they are stopped.</summary>
public class SoundSpawner : MonoBehaviour
{
    const float LoopFadeTime = 0.5f;

    public GameObject soundPrefab;

    static SoundSpawner instance;

    void Awake() => instance = this;

    /// <summary>Plays a clip once.</summary>
    /// <param name="parent">The sound follows this. Null leaves it at pos.</param>
    /// <param name="spatialBlend">0 = 2D, 1 = 3D.</param>
    public static void SpawnSound(Vector3 pos, Transform parent, string clipName, float spatialBlend = 0, float randomPitchScale = 0.1f, float volume = 0.75f)
    {
        var source = Create(pos, parent, clipName, spatialBlend, volume);
        if (source == null) return;
        source.pitch = Random.Range(1 - randomPitchScale, 1 + randomPitchScale);
        source.Play();
        Destroy(source.gameObject, source.clip.length + 1);
    }

    /// <summary>Starts a loop. End it with EndLoop.</summary>
    public static AudioSource SpawnSoundLoop(Vector3 pos, Transform parent, string clipName, float spatialBlend = 0, float volume = 0.75f)
    {
        var source = Create(pos, parent, clipName, spatialBlend, volume);
        if (source == null) return null;
        source.loop = true;
        source.Play();
        return source;
    }

    /// <summary>Fades a loop out, destroys it and clears the reference. Safe to call with null.</summary>
    public static void EndLoop(ref AudioSource loop)
    {
        if (loop != null && instance != null) instance.StartCoroutine(FadeAndDestroy(loop));
        loop = null;
    }

    static AudioSource Create(Vector3 pos, Transform parent, string clipName, float spatialBlend, float volume)
    {
        var clip = SoundLibrary.GetClip(clipName);
        if (clip == null || instance == null) return null;
        var rotation = parent != null ? parent.rotation : Quaternion.identity;
        var source = Instantiate(instance.soundPrefab, pos, rotation, parent).GetComponent<AudioSource>();
        source.clip = clip;
        source.spatialBlend = spatialBlend;
        source.volume = volume;
        return source;
    }

    static IEnumerator FadeAndDestroy(AudioSource source)
    {
        float startVolume = source.volume;
        for (float t = 0; t < LoopFadeTime; t += Time.unscaledDeltaTime)
        {
            // The parent may take the sound with it while it fades
            if (source == null) yield break;
            float left = 1f - t / LoopFadeTime;
            source.volume = startVolume * left * left * left;
            yield return null;
        }
        if (source != null) Destroy(source.gameObject);
    }
}
