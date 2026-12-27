using UnityEngine;

/// <summary>Shows where the aircraft is really going, as opposed to where it points.</summary>
public class GyroReticle : MonoBehaviour
{
    const float MinSpeed = 0.05f;

    [Tooltip("How far ahead the reticle is projected.")]
    public float aimDistance = 100f;
    [Tooltip("Share of the way covered per physics step.")]
    public float reticleLagSmoothing = 0.1f;

    PlayerAircraft player;
    Vector2 position;

    void Start()
    {
        player = GetComponentInParent<PlayerAircraft>();
        position = transform.localPosition;
    }

    void FixedUpdate()
    {
        Vector3 velocity = player.Body.linearVelocity;
        if (velocity.magnitude < MinSpeed) return;
        if (!player.Hud.TryProject(player.transform.position + velocity.normalized * aimDistance, out var target)) return;

        position = Vector2.Lerp(position, target, reticleLagSmoothing);
        transform.localPosition = position + new Vector2(0, HUD.VerticalOffset);
    }
}
