using UnityEngine;
using UnityEngine.UI;

/// <summary>Where to aim the selected guns to hit the locked target.</summary>
public class LeadReticle : MonoBehaviour
{
    const float FollowSpeed = 10f;

    PlayerAircraft player;
    Graphic image;

    void Start()
    {
        player = GetComponentInParent<PlayerAircraft>();
        image = GetComponent<Graphic>();
    }

    void Update()
    {
        var target = player.LockedTarget;
        var guns = player.Weapons.Current as Guns;
        image.enabled = target != null && guns != null;
        if (!image.enabled) return;

        // Bullets don't inherit the speed of the aircraft
        Ballistics.TryGetIntercept(guns.transform.position, guns.MuzzleSpeed, target.transform.position, target.Velocity, out var aimPoint);
        if (!player.Hud.TryProject(aimPoint, out var position)) return;
        position.y -= HUD.VerticalOffset;
        transform.localPosition = Vector2.Lerp(transform.localPosition, position, Time.deltaTime * FollowSpeed);
    }
}
