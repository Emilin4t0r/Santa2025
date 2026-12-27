using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The crosshair. Shows where the rounds of the selected guns go, also while the guns follow a target,
/// and a circle around everything they can reach. Flashes while auto aim is not on its target yet.
/// </summary>
public class GunReticle : MonoBehaviour
{
    [Tooltip("Circle around the area the guns can turn to. Its RectTransform has a radius of 1.")]
    [SerializeField] RectTransform aimCone;
    [Tooltip("How far away the hits are shown when nothing is locked, in metres.")]
    [SerializeField] float defaultRange = 600f;
    [Tooltip("Flashes while auto aim would miss the middle of the target by more than this, in metres.")]
    [SerializeField] float hitRadius = 4f;
    [Tooltip("Seconds between on and off.")]
    [SerializeField] float flashInterval = 0.1f;

    PlayerAircraft player;
    Graphic crosshair;
    float missingSince;

    void Start()
    {
        player = GetComponentInParent<PlayerAircraft>();
        crosshair = GetComponent<Graphic>();
    }

    // After the guns have turned
    void LateUpdate()
    {
        var hud = player.Hud;
        var guns = player.Weapons.Current as Guns;
        bool hasMiddle = hud.TryProjectDirection(player.transform.forward, out var middle);

        var hits = middle;
        bool hasHits = hasMiddle, willMiss = false;
        if (guns != null)
        {
            var target = player.LockedTarget;
            Vector3 origin = guns.transform.position, aimPoint = default;
            bool canHit = target != null
                && Ballistics.TryGetIntercept(origin, guns.MuzzleSpeed, target.transform.position, target.Velocity, out aimPoint);
            float range = target != null ? Vector3.Distance(origin, aimPoint) : defaultRange;
            if (guns.TryGetHitPoint(range, out var hitPoint))
            {
                hasHits = hud.TryProjectDirection(hitPoint - hud.EyePosition, out hits);
                // Only sideways: the hit point is not exactly as far away as the target
                float miss = Vector3.ProjectOnPlane(hitPoint - aimPoint, aimPoint - origin).magnitude;
                willMiss = target != null && guns.AutoAimAngle > 0 && (!canHit || miss > hitRadius);
            }
        }
        if (hasHits) hud.Place(transform, hits);
        Flash(willMiss);

        bool showCone = guns != null && guns.AutoAimAngle > 0 && hasMiddle;
        if (aimCone.gameObject.activeSelf != showCone) aimCone.gameObject.SetActive(showCone);
        if (!showCone) return;
        hud.Place(aimCone, middle);
        var edgeDirection = Quaternion.AngleAxis(guns.AutoAimAngle, player.transform.right) * player.transform.forward;
        if (hud.TryProjectDirection(edgeDirection, out var edge))
            aimCone.localScale = Vector3.one * Vector2.Distance(middle, edge);
    }

    void Flash(bool flashing)
    {
        // Starts visible, so swaying off the target for a moment doesn't make it flicker
        if (!flashing) missingSince = Time.time;
        crosshair.enabled = (int)((Time.time - missingSince) / flashInterval) % 2 == 0;
    }
}
