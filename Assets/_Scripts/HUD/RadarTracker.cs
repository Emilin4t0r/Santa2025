using UnityEngine;

/// <summary>Marker that follows one radar contact on the HUD. Hides while the bracket is on the same target.</summary>
public class RadarTracker : MonoBehaviour
{
    public float targetFollowSpeed;
    [Tooltip("For players. AI has the style of the shape.")]
    [SerializeField] HUDStyle playerStyle;

    PlayerAircraft player;
    Combatant target;
    HUDGraphic image;
    TrackerHealth healthBar;

    public RectTransform Rect { get; private set; }

    public void Initialize(PlayerAircraft owner, Combatant contact)
    {
        player = owner;
        target = contact;
        name = "Tracker " + contact.name;
        Rect = (RectTransform)transform;
        image = GetComponent<HUDGraphic>();
        if (contact.IsPlayer) image.Style = playerStyle;
        healthBar = GetComponentInChildren<TrackerHealth>();
        healthBar.Bind(contact.Health);
        if (TryGetTargetPosition(out var position)) transform.localPosition = position;
    }

    void LateUpdate()
    {
        if (target == null) return;

        bool visible = player.LockedTarget != target;
        if (image.enabled != visible)
        {
            image.enabled = visible;
            healthBar.gameObject.SetActive(visible);
        }
        if (TryGetTargetPosition(out var position))
            transform.localPosition = Vector2.Lerp(transform.localPosition, position, targetFollowSpeed * Time.deltaTime);
    }

    bool TryGetTargetPosition(out Vector2 position)
    {
        bool visible = player.Hud.TryProject(target.transform.position, out position);
        position.y -= HUD.VerticalOffset;
        return visible;
    }
}
