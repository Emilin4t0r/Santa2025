using UnityEngine;

/// <summary>
/// Fixed set of AudioSources for frequent, short world sounds such as bullet hits.
/// When all are busy, the one that started first is reused.
/// </summary>
public class SoundPool : MonoBehaviour
{
    static SoundPool instance;

    [Tooltip("Number of pooled AudioSources (fixed).")]
    public int poolSize = 10;
    [Tooltip("Prefab that contains an AudioSource.")]
    public GameObject audioSourcePrefab;
    [Tooltip("Whether sounds are 3D when the caller doesn't say.")]
    public bool defaultSpatial = true;

    AudioSource[] sources;
    float[] startedAt;

    void Awake()
    {
        instance = this;
        sources = new AudioSource[Mathf.Max(1, poolSize)];
        startedAt = new float[sources.Length];
        for (int i = 0; i < sources.Length; i++)
        {
            sources[i] = Instantiate(audioSourcePrefab, transform).GetComponent<AudioSource>();
            sources[i].playOnAwake = false;
        }
    }

    public static void Play(string clipName, Vector3 position, float volume = 0.75f, float randomPitchScale = 0.1f, bool? spatial = null)
    {
        if (instance == null) return;
        var clip = SoundLibrary.GetClip(clipName);
        if (clip == null) return;

        int slot = instance.GetSlot();
        var source = instance.sources[slot];
        source.Stop();
        source.transform.position = position;
        source.spatialBlend = spatial ?? instance.defaultSpatial ? 1f : 0f;
        source.pitch = Random.Range(1f - randomPitchScale, 1f + randomPitchScale);
        source.PlayOneShot(clip, volume);
        instance.startedAt[slot] = Time.time;
    }

    int GetSlot()
    {
        int oldest = 0;
        for (int i = 0; i < sources.Length; i++)
        {
            if (!sources[i].isPlaying) return i;
            if (startedAt[i] < startedAt[oldest]) oldest = i;
        }
        return oldest;
    }
}
