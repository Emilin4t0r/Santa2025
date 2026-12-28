using UnityEngine;

/// <summary>The pilot's head: free look, zoom, and how speed and hard turns feel.</summary>
public class CameraController : MonoBehaviour
{
    const float MinShakeSpeed = 100f;
    const float MinShakePitch = 0.75f;
    const float FlapsHintPitch = 0.95f;
    const float FlapsHintTime = 2f;
    const float ShakeInterval = 1f / 60f;

    [Tooltip("Lower and upper limit of free look, in degrees.")]
    public float min = -60f, max = 60f;
    [Tooltip("Of free look, at 100% in the settings.")]
    public float sensitivity;

    [Header("Field of view")]
    [SerializeField] float normalFov = 70f;
    [SerializeField] float zoomedFov = 50f;
    [Tooltip("Widest change of the field of view due to speed.")]
    public float speedZoomPower = 5;
    [Tooltip("Speed in m/s at which the field of view is widest.")]
    [SerializeField] float fullZoomSpeed = 250f;

    PlayerAircraft player;
    Vector3 startRotation;
    Vector2 look;
    float hardPitchTime, nextShake;
    bool freeLooking;

    void Start()
    {
        player = GetComponentInParent<PlayerAircraft>();
        startRotation = transform.localEulerAngles;
    }

    void Update()
    {
        var input = player.Input.Current;
        if (input.FreeLook != freeLooking) SetFreeLook(input.FreeLook);

        if (freeLooking)
        {
            Vector2 turn = input.LookDelta * (sensitivity * Settings.FreeLookSensitivity);
            look.x = Mathf.Clamp(look.x + turn.x, min, max);
            look.y = Mathf.Clamp(look.y + turn.y, min, max);
            transform.localEulerAngles = new Vector3(-look.y, look.x, 0);
        }
        else
        {
            transform.localEulerAngles = startRotation + new Vector3(input.Stick.y * 0.75f, -input.Pedals * 0.2f, -input.Stick.x * 0.75f);
        }

        float speed = player.Body.linearVelocity.magnitude;
        if (Camera.main != null)
            Camera.main.fieldOfView = input.Zoom
                ? zoomedFov
                : normalFov + (Mathf.Clamp01(speed / fullZoomSpeed) - 0.5f) * speedZoomPower;

        if (player.HasPower && !freeLooking) FeelTurn(speed);
    }

    // Shot down while looking around: the next aircraft needs the cursor
    void OnDisable()
    {
        if (freeLooking) SetFreeLook(false);
    }

    void SetFreeLook(bool active)
    {
        freeLooking = active;
        look = new Vector2(0, active ? 5 : 0);
        if (MouseAim.Instance != null) MouseAim.Instance.SetVisible(!active);
    }

    void FeelTurn(float speed)
    {
        float pitch = player.Controller.Pitch;
        if (speed <= MinShakeSpeed || Mathf.Abs(pitch) <= MinShakePitch)
        {
            hardPitchTime = 0;
            return;
        }

        if (Time.time >= nextShake)
        {
            nextShake = Time.time + ShakeInterval;
            float force = pitch * speed / 100;
            player.ShakeCamera(force / 15, force * 15, 1f);
        }

        // Somebody who keeps pulling as hard as possible may not know about flaps
        hardPitchTime = Mathf.Abs(pitch) > FlapsHintPitch ? hardPitchTime + Time.deltaTime : 0;
        if (hardPitchTime > FlapsHintTime) TooltipSpawner.Show(Tooltip.Flaps);
    }
}
