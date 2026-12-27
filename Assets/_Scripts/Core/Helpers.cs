using UnityEngine;

public static class Helpers
{
    const float CloseExplosionDistance = 500f;

    /// <summary>
    /// Adds spaces to float values of thousands for neat display.
    /// Example: 10000f -> "10 000"
    /// </summary>
    public static string FormatSpaceIntoThousands(float value)
    {
        int rounded = Mathf.RoundToInt(value);
        return rounded.ToString("#,0", System.Globalization.CultureInfo.InvariantCulture).Replace(",", " ");
    }

    /// <summary>Plays the close or the far explosion sound, depending on where the listener is.</summary>
    public static void ExplosionSound(Vector3 pos)
    {
        var camera = Camera.main;
        bool close = camera == null || Vector3.Distance(camera.transform.position, pos) < CloseExplosionDistance;
        SoundPool.Play(close ? Sfx.MissileExplodeClose : Sfx.MissileExplodeFar, pos, close ? 0.65f : 0.75f);
    }
}
