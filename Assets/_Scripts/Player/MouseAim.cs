using UnityEngine;

/// <summary>The virtual stick: a cursor that the mouse pushes around the screen.</summary>
public class MouseAim : MonoBehaviour
{
    // Stick is this far out at full deflection of the controls, which leaves some dead travel at the edges
    const float FullDeflection = 75f;
    // Coming back to the window, the mouse jumps by as far as it was moved elsewhere
    const float IgnoreAfterFocus = 0.2f;

    public static MouseAim Instance { get; private set; }

    public RectTransform fakeCursor;
    public RectTransform canvasRect;
    public float baseSensitivity;
    [Tooltip("Value at the edge of the screen. 75 is full deflection.")]
    public float steerForce = 2f;

    Vector2 position;
    float ignoreMouseUntil;

    /// <summary>1 is full deflection. Goes beyond 1 near the edges of the screen.</summary>
    public Vector2 Stick { get; private set; }

    void Awake() => Instance = this;

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start() => LockMouse();

    void OnApplicationFocus(bool focused)
    {
        if (!focused) return;
        ignoreMouseUntil = Time.unscaledTime + IgnoreAfterFocus;
        var match = MatchController.Instance;
        if (!GameSession.IsPaused && (match == null || match.State != MatchState.Ended)) LockMouse();
    }

    static void LockMouse()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void Move(Vector2 mouseDelta)
    {
        Vector2 edge = canvasRect.sizeDelta * 0.5f;
        // No size while the window is minimized
        if (!Application.isFocused || Time.unscaledTime < ignoreMouseUntil || !(edge.x > 0 && edge.y > 0)) return;
        position += mouseDelta * (baseSensitivity * Settings.MouseSensitivity);
        position = Vector2.Max(-edge, Vector2.Min(edge, position));
        // All of it stays visible, also when the stick is in a corner
        Vector2 visibleEdge = edge - fakeCursor.sizeDelta * 0.5f;
        fakeCursor.anchoredPosition = Vector2.Max(-visibleEdge, Vector2.Min(visibleEdge, position));
        Stick = position / edge * (steerForce / FullDeflection);
    }

    public void SetVisible(bool visible)
    {
        if (fakeCursor != null) fakeCursor.gameObject.SetActive(visible);
    }
}
