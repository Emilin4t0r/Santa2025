using UnityEngine;

/// <summary>Everything a pilot can do in one frame. The rest of the game only ever sees this.</summary>
public struct PilotInputFrame
{
    // Flight, all -1..1
    public float Pitch, Yaw, Roll;
    /// <summary>+1 while increasing, -1 while decreasing.</summary>
    public float Throttle;
    public bool ToggleFlaps, ToggleBrakes;

    // Weapons
    public bool FirePressed, FireHeld;
    public bool LaunchFlares;
    public bool LockTarget;
    /// <summary>+1 or -1 to go to the next or previous weapon.</summary>
    public int WeaponScroll;
    /// <summary>Weapon slot + 1, so that a default frame selects nothing. Use WeaponSlot to read it.</summary>
    public int WeaponSlotPlusOne;
    public readonly int WeaponSlot => WeaponSlotPlusOne - 1;

    // Cockpit
    /// <summary>Position of the virtual stick, for the yokes and the camera.</summary>
    public Vector2 Stick;
    /// <summary>Position of the A/D axis.</summary>
    public float Pedals;
    public bool Zoom, FreeLook;
    public Vector2 LookDelta;
    public bool ToggleHudMode;
    public bool SelfDestruct;
}

/// <summary>Where input comes from: this computer, the network, a test or a bot.</summary>
public interface IPilotInputSource
{
    PilotInputFrame ReadFrame();
}

/// <summary>Reads one input frame per rendered frame, before anything else on the aircraft runs.</summary>
[DefaultExecutionOrder(-200)]
public class PilotInput : MonoBehaviour
{
    public IPilotInputSource Source { get; set; } = new LocalPilotInput();
    public PilotInputFrame Current { get; private set; }

    // The pause menu only stops the pilot on this computer
    void Update() => Current = Source == null || (GameSession.IsPaused && Source is LocalPilotInput) ? default : Source.ReadFrame();

    void OnDisable() => Current = default;
}
