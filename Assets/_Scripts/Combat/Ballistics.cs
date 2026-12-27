using UnityEngine;

public static class Ballistics
{
    /// <summary>
    /// Where to aim so that a projectile with constant speed meets a target with constant velocity.
    /// Solves |r + v t| = s t for the smallest positive t.
    /// </summary>
    /// <returns>False if the projectile can never catch the target. The point is then the target itself.</returns>
    public static bool TryGetIntercept(Vector3 shooter, float projectileSpeed, Vector3 target, Vector3 targetVelocity, out Vector3 point)
    {
        point = target;
        if (projectileSpeed <= 0f) return false;

        Vector3 r = target - shooter;
        float a = Vector3.Dot(targetVelocity, targetVelocity) - projectileSpeed * projectileSpeed;
        float b = 2f * Vector3.Dot(r, targetVelocity);
        float c = Vector3.Dot(r, r);
        float t;

        if (Mathf.Abs(a) < 1e-6f)
        {
            // Same speed: the equation is linear
            if (Mathf.Abs(b) < 1e-6f) return false;
            t = -c / b;
        }
        else
        {
            float discriminant = b * b - 4f * a * c;
            if (discriminant < 0f) return false;
            float root = Mathf.Sqrt(discriminant);
            float t1 = (-b + root) / (2f * a);
            float t2 = (-b - root) / (2f * a);
            t = t1 > 0f && t2 > 0f ? Mathf.Min(t1, t2) : Mathf.Max(t1, t2);
        }

        if (t <= 0f) return false;
        point = target + targetVelocity * t;
        return true;
    }

    /// <summary>Forward direction of a barrel with random spread applied.</summary>
    public static Vector3 Spread(Transform barrel, float inaccuracy)
    {
        Vector3 deviation = Random.insideUnitCircle * inaccuracy;
        return barrel.rotation * (Vector3.forward + deviation).normalized;
    }
}
