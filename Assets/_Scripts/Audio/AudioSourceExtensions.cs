using System.Collections;
using UnityEngine;

public static class AudioSourceExtensions
{
    /// <summary>Coroutine: fades to silence, stops, and puts the volume back for the next time it is played.</summary>
    public static IEnumerator FadeOutAndStop(this AudioSource source, float duration)
    {
        float startVolume = source.volume;
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            source.volume = Mathf.Lerp(startVolume, 0f, t / duration);
            yield return null;
        }
        source.Stop();
        source.volume = startVolume;
    }
}
