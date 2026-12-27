using UnityEngine;

/// <summary>Estimates where shots hit the ground.</summary>
public class GunToGroundReticle : MonoBehaviour
{
    const float DefaultBulletSpeed = 1000f;

    public LayerMask groundLayerMask;

    PlayerAircraft player;
    RectTransform rect, canvas;

    void Start()
    {
        player = GetComponentInParent<PlayerAircraft>();
        rect = GetComponent<RectTransform>();
        canvas = player.Hud.GetComponent<RectTransform>();
    }

    void Update()
    {
        var guns = player.Weapons.Current as Guns;
        var gun = player.Weapons.transform;
        Vector3 velocity = gun.forward * (guns != null ? guns.MuzzleSpeed : DefaultBulletSpeed);
        float time = 2 * velocity.y / Physics.gravity.y;
        Vector3 hitPoint = gun.position + velocity * time;
        if (Physics.Raycast(hitPoint, Vector3.down, out var hit, Mathf.Infinity, groundLayerMask)) hitPoint = hit.point;

        if (Camera.main == null) return;
        rect.anchoredPosition = Vector2.Scale(Camera.main.WorldToViewportPoint(hitPoint), canvas.sizeDelta);
    }
}
