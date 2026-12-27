using UnityEngine;

public class AircraftCollision : MonoBehaviour
{
    public WheelCollider[] wheels;

    /// <summary>True while any wheel touches the ground.</summary>
    public bool IsGrounded { get; private set; }

    void FixedUpdate()
    {
        IsGrounded = false;
        foreach (var wheel in wheels) IsGrounded |= wheel.isGrounded;
    }
}
