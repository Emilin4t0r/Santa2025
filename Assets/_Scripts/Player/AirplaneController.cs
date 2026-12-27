using System.Collections.Generic;
using UnityEngine;

/// <summary>Turns pilot input into control surfaces, thrust and brakes.</summary>
[RequireComponent(typeof(AircraftPhysics))]
public class AirplaneController : MonoBehaviour
{
    const float FlapsAngle = 0.15f;
    const float BrakesTorque = 100f;

    [SerializeField] List<AeroSurface> controlSurfaces = null;
    [SerializeField] List<WheelCollider> wheels = null;
    [SerializeField] float rollControlSensitivity = 0.2f;
    [SerializeField] float pitchControlSensitivity = 0.2f;
    [SerializeField] float yawControlSensitivity = 0.2f;

    [Range(-1, 1)] public float Pitch;
    [Range(-1, 1)] public float Yaw;
    [Range(-1, 1)] public float Roll;
    [Range(0, 1)] public float flap;
    [Range(0, 1)] public float thrustPercent;
    public float brakesTorque;

    AircraftPhysics aircraftPhysics;
    PilotInput input;

    public Rigidbody Body { get; private set; }
    public bool FlapsOut => flap > 0;

    void Awake()
    {
        aircraftPhysics = GetComponent<AircraftPhysics>();
        Body = GetComponent<Rigidbody>();
        if (!TryGetComponent(out input)) input = gameObject.AddComponent<PilotInput>();
    }

    void Update()
    {
        if (GameSession.IsPaused) return;

        var frame = input.Current;
        Pitch = frame.Pitch;
        Yaw = frame.Yaw;
        Roll = frame.Roll;
        thrustPercent = Mathf.Clamp01(thrustPercent + frame.Throttle * Time.deltaTime);
        if (frame.ToggleFlaps) flap = FlapsOut ? 0 : FlapsAngle;
        if (frame.ToggleBrakes) brakesTorque = brakesTorque > 0 ? 0 : BrakesTorque;
    }

    void FixedUpdate()
    {
        SetControlSurfacesAngles();
        aircraftPhysics.SetThrustPercent(thrustPercent);
        foreach (var wheel in wheels)
        {
            wheel.brakeTorque = brakesTorque;
            // small torque to wake up wheel collider
            wheel.motorTorque = 0.01f;
        }
    }

    void SetControlSurfacesAngles()
    {
        foreach (var surface in controlSurfaces)
        {
            if (surface == null || !surface.IsControlSurface) continue;
            float angle = surface.InputType switch
            {
                ControlInputType.Pitch => Pitch * pitchControlSensitivity,
                ControlInputType.Roll => Roll * rollControlSensitivity,
                ControlInputType.Yaw => Yaw * yawControlSensitivity,
                ControlInputType.Flap => flap,
                _ => 0f
            };
            surface.SetFlapAngle(angle * surface.InputMultiplyer);
        }
    }

    void OnDrawGizmos()
    {
        if (!Application.isPlaying) SetControlSurfacesAngles();
    }
}
