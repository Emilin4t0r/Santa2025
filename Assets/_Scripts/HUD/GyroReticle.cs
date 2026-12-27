using UnityEngine;

/// <summary>Shows where the aircraft is going, as opposed to where it points.</summary>
public class GyroReticle : MonoBehaviour
{
    [Tooltip("The aircraft always flies this many degrees above its nose. Taken off, so the marker is in the middle in straight flight.")]
    [SerializeField] float straightFlightAngle = 3f;
    [Tooltip("How fast the marker follows. Higher is faster.")]
    [SerializeField] float followSpeed = 5f;
    [Tooltip("In m/s. The marker stays in the middle below the first speed, and works fully from the second.")]
    [SerializeField] Vector2 speedRange = new(40, 80);

    PlayerAircraft player;
    // Relative to the aircraft
    Vector3 direction = Vector3.forward;

    void Start() => player = GetComponentInParent<PlayerAircraft>();

    void LateUpdate()
    {
        var target = Vector3.forward;
        Vector3 velocity = player.transform.InverseTransformDirection(player.Body.linearVelocity);
        float share = Mathf.InverseLerp(speedRange.x, speedRange.y, velocity.magnitude);
        if (share > 0)
            target = Vector3.Slerp(target, Quaternion.Euler(straightFlightAngle, 0, 0) * velocity.normalized, share);

        direction = Vector3.Slerp(direction, target, 1 - Mathf.Exp(-followSpeed * Time.deltaTime));
        if (player.Hud.TryProjectDirection(player.transform.TransformDirection(direction), out var position))
            player.Hud.Place(transform, position);
    }
}
