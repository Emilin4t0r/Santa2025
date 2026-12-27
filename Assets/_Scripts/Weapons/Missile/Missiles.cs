using System.Collections.Generic;
using UnityEngine;

public enum LockState { None, Seeking, Locked }

/// <summary>
/// Launcher for guided missiles. First press of the trigger starts seeking, the next one after
/// a lock fires. Radar missiles need the bracket on the target the whole time, IR missiles don't.
/// </summary>
public class Missiles : WeaponSystem
{
    readonly List<Missile> missiles = new();
    AudioSource seekSound, lockSound;
    float lockTimer;

    GuidedMissileStats Guided => (GuidedMissileStats)Stats;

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
            if (Guided.requireRadarLock && Owner.LockedTarget == null)
            {
                SetState(LockState.None);
                return;
            }
            lockTimer += Time.fixedDeltaTime;
            if (lockTimer <= Guided.timeToLock) return;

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
            bool keepsLock = Guided.requireRadarLock ? Owner.LockedTarget == LockTarget : Owner.Radar.Contains(LockTarget);
            if (!keepsLock) SetState(LockState.None);
        }
    }

    void StartSeeking()
    {
        if (Guided.requireRadarLock && Owner.LockedTarget == null)
        {
            TooltipSpawner.Show(Tooltip.RadarMissile);
            return;
        }
        if (!Guided.requireRadarLock && Owner.Radar.Contacts.Count == 0) return;

        lockTimer = 0;
        SetState(LockState.Seeking);
    }

    void Fire()
    {
        var missile = missiles[0];
        missiles.RemoveAt(0);
        LaunchMissile(missile, LockTarget);
        Ammo = missiles.Count;
        SetState(LockState.None);
        Owner.ShakeCamera(Guided.launchShake);
    }

    public override void LaunchCopy(int number, Combatant target)
    {
        if (missiles.Count == 0) return;
        var missile = missiles[0];
        missiles.RemoveAt(0);
        LaunchMissileCopy(missile, number, target);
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
