using UnityEngine;

/// <summary>Root of the HUD canvas of one aircraft.</summary>
public class HUD : MonoBehaviour
{
    public enum HUDMode { AirToAir, AirToGround }

    /// <summary>The whole HUD sits this much lower than the centre of its canvas.</summary>
    public const float VerticalOffset = -0.25f;

    public HUDMode hudMode;
    public GameObject airToAir, airToGround;
    public RectTransform[] offsetElements;

    PlayerAircraft player;
    RectTransform rect;
    Transform eye;

    void Awake()
    {
        player = GetComponentInParent<PlayerAircraft>();
        rect = GetComponent<RectTransform>();
        eye = player.GetComponentInChildren<CameraController>(true).transform;
    }

    void Start()
    {
        foreach (var element in offsetElements)
            element.localPosition += new Vector3(0, VerticalOffset, 0);
    }

    void Update()
    {
        if (!player.Input.Current.ToggleHudMode) return;
        hudMode = hudMode == HUDMode.AirToAir ? HUDMode.AirToGround : HUDMode.AirToAir;
        airToAir.SetActive(hudMode == HUDMode.AirToAir);
        airToGround.SetActive(hudMode == HUDMode.AirToGround);
    }

    /// <summary>Where the pilot looks from. Unlike the camera it doesn't shake.</summary>
    public Vector3 EyePosition => eye.position;

    /// <summary>Position on the HUD canvas in a direction from the pilot's eye. Steady while the camera shakes.</summary>
    /// <returns>False if the direction doesn't go through the HUD.</returns>
    public bool TryProjectDirection(Vector3 direction, out Vector2 position)
    {
        Vector3 origin = rect.InverseTransformPoint(eye.position);
        Vector3 ray = rect.InverseTransformVector(direction);
        float distance = -origin.z / ray.z;
        position = origin + ray * distance;
        return distance > 0 && !float.IsInfinity(distance);
    }

    /// <summary>Moves an element to a position on the HUD canvas, whatever its parents are.</summary>
    public void Place(Transform element, Vector2 position) => element.position = rect.TransformPoint(position);

    /// <summary>Position on the HUD canvas that covers a point in the world.</summary>
    /// <returns>False if the point is behind the camera.</returns>
    public bool TryProject(Vector3 worldPoint, out Vector2 position)
    {
        position = default;
        var camera = Camera.main;
        if (camera == null) return false;
        Vector3 screen = camera.WorldToScreenPoint(worldPoint);
        return screen.z > 0 && RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, screen, camera, out position);
    }
}
