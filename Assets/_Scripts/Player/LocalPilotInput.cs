using UnityEngine;

/// <summary>Keyboard and mouse. The only place in the game that knows about keys used in flight.</summary>
public class LocalPilotInput : IPilotInputSource
{
    const int WeaponSlots = 6;

    float heldAxis;

    public PilotInputFrame ReadFrame()
    {
        bool freeLook = Input.GetKey(KeyCode.C);
        var mouse = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        // While looking around the mouse moves the head, and the stick stays where it was
        var aim = MouseAim.Instance;
        if (aim != null && !freeLook) aim.Move(mouse);
        Vector2 stick = aim != null ? aim.Stick : Vector2.zero;
        if (!freeLook) heldAxis = Mathf.Clamp(stick.x, -1, 1);

        bool rollWithKeys = Settings.UseADForRoll;
        return new PilotInputFrame
        {
            Pitch = Mathf.Clamp(vertical - (freeLook ? 0 : stick.y), -1, 1),
            Roll = rollWithKeys ? horizontal : heldAxis,
            Yaw = rollWithKeys ? -heldAxis : -horizontal,
            Throttle = (Input.GetKey(KeyCode.LeftShift) ? 1 : 0) - (Input.GetKey(KeyCode.LeftControl) ? 1 : 0),
            ToggleFlaps = Input.GetKeyDown(KeyCode.F),
            ToggleBrakes = Input.GetKeyDown(KeyCode.B),

            FirePressed = Input.GetKeyDown(KeyCode.Mouse0),
            FireHeld = Input.GetKey(KeyCode.Mouse0),
            LaunchFlares = Input.GetKeyDown(KeyCode.Space),
            LockTarget = Input.GetKeyDown(KeyCode.Mouse2),
            WeaponScroll = scroll > 0 ? 1 : scroll < 0 ? -1 : 0,
            WeaponSlotPlusOne = ReadWeaponSlot(),

            Stick = stick,
            Pedals = horizontal,
            Zoom = Input.GetKey(KeyCode.Mouse1),
            FreeLook = freeLook,
            LookDelta = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")),
            ToggleHudMode = Input.GetKeyDown(KeyCode.E),
            SelfDestruct = Input.GetKeyDown(KeyCode.Delete),
        };
    }

    static int ReadWeaponSlot()
    {
        for (int i = 0; i < WeaponSlots; i++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) return i + 1;
        return 0;
    }
}
