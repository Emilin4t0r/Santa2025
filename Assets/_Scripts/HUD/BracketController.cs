using System.Collections;
using UnityEngine;

/// <summary>The bracket on the HUD, and the radar lock that belongs to it.</summary>
public class BracketController : MonoBehaviour
{
    const float FlashInterval = 0.1f;

    public RectTransform gtgReticle;
    public Transform radarTrackerParent;
    public float bracketFollowSpeed;
    [Tooltip("Seconds to acquire a lock.")]
    public float lockTime;
    [Tooltip("Style of the bracket while it is on a target.")]
    [SerializeField] HUDStyle targetStyle;
    [Tooltip("Same, if the target is a player and not AI.")]
    [SerializeField] HUDStyle playerStyle;

    PlayerAircraft player;
    Targeter targeter;
    BracketHealth healthBar;
    HUDGraphic graphic;
    Combatant locked;
    bool acquiring;

    /// <summary>Null if nothing is locked.</summary>
    public Combatant LockedTarget => locked != null ? locked : null;

    void Awake()
    {
        player = GetComponentInParent<PlayerAircraft>();
        graphic = GetComponent<HUDGraphic>();
        healthBar = GetComponentInChildren<BracketHealth>(true);
        healthBar.gameObject.SetActive(false);
    }

    void Start() => targeter = player.GetComponentInChildren<Targeter>(true);

    void Update()
    {
        if (player.Hud.hudMode == HUD.HUDMode.AirToGround)
        {
            MoveTo(gtgReticle, HUD.VerticalOffset);
            graphic.Style = null;
            return;
        }

        // Also covers a target that was shot down, because the radar drops it
        if (!ReferenceEquals(locked, null) && !player.Radar.Contains(locked)) Unlock();

        if (player.Input.Current.LockTarget && !acquiring) StartCoroutine(AcquireLock());

        var tracker = player.Radar.GetTracker(locked);
        if (tracker != null) MoveTo(tracker.transform, HUD.VerticalOffset);
        else MoveTo(radarTrackerParent, 0);
        graphic.Style = tracker == null ? null : locked.IsPlayer ? playerStyle : targetStyle;
    }

    void MoveTo(Transform reticle, float offset)
    {
        Vector3 destination = reticle.localPosition + new Vector3(0, offset, 0);
        transform.localPosition = Vector2.Lerp(transform.localPosition, destination, bracketFollowSpeed * Time.deltaTime);
    }

    IEnumerator AcquireLock()
    {
        Unlock();
        if (player.Radar.Contacts.Count == 0) yield break;

        acquiring = true;
        targeter.Flash(lockTime, FlashInterval);
        var sound = SoundSpawner.SpawnSoundLoop(transform.position, transform, Sfx.RadarAcquire);
        yield return new WaitForSeconds(lockTime);
        SoundSpawner.EndLoop(ref sound);
        acquiring = false;

        // Whoever is closest to the crosshair by now
        var target = player.Radar.ClosestToCrosshair();
        if (target != null) Lock(target);
    }

    void Lock(Combatant target)
    {
        locked = target;
        targeter.Show(true);
        healthBar.gameObject.SetActive(true);
        healthBar.Bind(target.Health);
        SoundSpawner.SpawnSound(transform.position, transform, Sfx.RadarLock, 0, 0);
        if (player.Weapons.Current != null && player.Weapons.Current.IsGun) TooltipSpawner.Show(Tooltip.LeadIndicator);
    }

    void Unlock()
    {
        locked = null;
        healthBar.Bind(null);
        healthBar.gameObject.SetActive(false);
        targeter.Show(false);
    }
}
