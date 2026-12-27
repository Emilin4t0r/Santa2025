using System.Collections.Generic;
using UnityEngine;

public enum LockState { None, Seeking, Locked }

/// <summary>
/// Launcher for guided missiles. First press of the trigger starts seeking, the next one after
/// a lock fires. Radar missiles need the bracket on the target the whole time, IR missiles don't.
/// </summary>
public class Missiles : WeaponSystem
{
    [Tooltip("Seconds of seeking before the lock.")]
    public float timeToLock;
    public bool requireRadarLock = true;

    readonly List<Missile> missiles = new();
    AudioSource seekSound, lockSound;
    float lockTimer;

    public LockState State { get; private set; }
    /// <summary>Only set while Locked.</summary>
    public Combatant LockTarget { get; private set; }

    public override void Reload()
    {
        missiles.Clear();
        missiles.AddRange(GetComponentsInChildren<Missile>(true));
        Ammo = missiles.Count;
    }

    protected override void OnDeselected() => SetState(LockState.None);

    void OnDisable() => SetState(LockState.None);

    void Update()
    {
        if (!CanOperate || !IsSelected || !Owner.Input.Current.FirePressed) return;

        if (missiles.Count == 0) PlayEmptyClick();
        else if (State == LockState.Locked) Fire();
        else if (State == LockState.None) StartSeeking();
    }

    void FixedUpdate()
    {
        if (Owner == null) return;

        if (State == LockState.Seeking)
        {
            if (requireRadarLock && Owner.LockedTarget == null)
            {
                SetState(LockState.None);
                return;
            }
            lockTimer += Time.fixedDeltaTime;
            if (lockTimer <= timeToLock) return;

            var target = Owner.LockedTarget;
            if (target == null) target = Owner.Radar.ClosestToCrosshair();
            if (target == null)
            {
                SetState(LockState.None);
                return;
            }
            SetState(LockState.Locked, target);
            TooltipSpawner.Show(Tooltip.FireMissile);
        }
        else if (State == LockState.Locked)
        {
            bool keepsLock = requireRadarLock ? Owner.LockedTarget == LockTarget : Owner.Radar.Contains(LockTarget);
            if (!keepsLock) SetState(LockState.None);
        }
    }

    void StartSeeking()
    {
        if (requireRadarLock && Owner.LockedTarget == null)
        {
            TooltipSpawner.Show(Tooltip.RadarMissile);
            return;
        }
        if (!requireRadarLock && Owner.Radar.Contacts.Count == 0) return;

        lockTimer = 0;
        SetState(LockState.Seeking);
    }

    void Fire()
    {
        var missile = missiles[0];
        missiles.RemoveAt(0);
        missile.Launch(Owner.Combatant, LockTarget);
        Ammo = missiles.Count;
        SetState(LockState.None);
        Owner.ShakeCamera(0.75f, 15, 0.5f);
    }

    void SetState(LockState state, Combatant target = null)
    {
        State = state;
        LockTarget = target;

        if (state == LockState.Seeking) seekSound = seekSound != null ? seekSound : StartLoop(Sfx.MissileAcquire);
        else SoundSpawner.EndLoop(ref seekSound);

        if (state == LockState.Locked) lockSound = lockSound != null ? lockSound : StartLoop(Sfx.MissileLock);
        else SoundSpawner.EndLoop(ref lockSound);
    }

    AudioSource StartLoop(string clip) => SoundSpawner.SpawnSoundLoop(transform.position, transform, clip);
}
