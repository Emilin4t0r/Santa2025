using TMPro;
using UnityEngine;

/// <summary>Texts about the locked target, the targeting mode, and the state of the missile lock.</summary>
public class TargetInfo : MonoBehaviour
{
    const float MetresPerSecondToKmh = 3.6f;
    static readonly Vector3 CircleRestPosition = new(0, 60, 0);

    public TextMeshProUGUI target, targetingComputerState, mslLock;
    [Tooltip("Seconds between flashes while a missile is seeking.")]
    public float f_mLock;
    public float targetInfoUpdateFreq;

    PlayerAircraft player;
    BracketController bracket;
    Transform lockCircle;
    float nextInfoUpdate, nextFlash;

    void Start()
    {
        player = GetComponentInParent<PlayerAircraft>();
        bracket = player.GetComponentInChildren<BracketController>(true);
        lockCircle = mslLock.transform.GetChild(0);
        ShowMissileLock(false);
    }

    void Update()
    {
        targetingComputerState.text = player.Hud.hudMode == HUD.HUDMode.AirToAir ? "AIR COMBAT" : "GROUND STRIKE";
        UpdateTargetText();
        UpdateMissileLock();
    }

    void UpdateTargetText()
    {
        var locked = player.LockedTarget;
        if (locked == null)
        {
            target.text = "";
            nextInfoUpdate = 0;
            return;
        }

        target.rectTransform.position = bracket.transform.position;
        if (Time.time < nextInfoUpdate) return;
        nextInfoUpdate = Time.time + targetInfoUpdateFreq;
        int distance = (int)Vector3.Distance(player.transform.position, locked.transform.position);
        int speed = (int)(locked.Velocity.magnitude * MetresPerSecondToKmh);
        string title = string.IsNullOrEmpty(locked.DisplayName) ? "TARGET" : locked.DisplayName;
        target.text = $"{title}\n{distance:D4} m\n{speed:D4} km/h\n";
    }

    void UpdateMissileLock()
    {
        var missiles = player.Weapons.Current as Missiles;
        switch (missiles != null ? missiles.State : LockState.None)
        {
            case LockState.Seeking:
                mslLock.text = "ACQUIRING";
                if (Time.time > nextFlash)
                {
                    nextFlash = Time.time + f_mLock;
                    mslLock.gameObject.SetActive(!mslLock.gameObject.activeSelf);
                }
                MoveCircleTo(player.LockedTarget);
                break;

            case LockState.Locked:
                mslLock.text = "LOCK";
                mslLock.gameObject.SetActive(true);
                MoveCircleTo(missiles.LockTarget);
                break;

            default:
                if (mslLock.gameObject.activeSelf) ShowMissileLock(false);
                break;
        }
    }

    void ShowMissileLock(bool visible)
    {
        mslLock.gameObject.SetActive(visible);
        lockCircle.localPosition = CircleRestPosition;
    }

    void MoveCircleTo(Combatant contact)
    {
        var tracker = player.Radar.GetTracker(contact);
        if (tracker != null)
            lockCircle.localPosition = lockCircle.parent.InverseTransformPoint(tracker.transform.position);
    }
}
