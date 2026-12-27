using UnityEngine;

/// <summary>The virtual stick: a cursor that the mouse pushes around the screen.</summary>
public class MouseAim : MonoBehaviour
{
    // Stick is this far out at full deflection of the controls, which leaves some dead travel at the edges
    const float FullDeflection = 75f;

    public static MouseAim Instance { get; private set; }

    public RectTransform fakeCursor;
    public RectTransform canvasRect;
    public float baseSensitivity;
    [Tooltip("Value at the edge of the screen. 75 is full deflection.")]
    public float steerForce = 2f;

    Vector2 position;

    /// <summary>1 is full deflection. Goes beyond 1 near the edges of the screen.</summary>
    public Vector2 Stick { get; private set; }

    void Awake() => Instance = this;

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void Move(Vector2 mouseDelta)
    {
        Vector2 edge = canvasRect.sizeDelta * 0.5f;
        position += mouseDelta * (baseSensitivity * Settings.MouseSensitivity);
        position = Vector2.Max(-edge, Vector2.Min(edge, position));
        fakeCursor.anchoredPosition = position;
        Stick = position / edge * (steerForce / FullDeflection);
    }

    public void SetVisible(bool visible)
    {
        if (fakeCursor != null) fakeCursor.gameObject.SetActive(visible);
    }
}
