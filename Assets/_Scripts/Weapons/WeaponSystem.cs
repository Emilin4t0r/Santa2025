using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Fires all mounted weapons of one group. Reads the trigger from the owner's input, never from the keyboard.
/// </summary>
public abstract class WeaponSystem : MonoBehaviour
{
    [SerializeField] WeaponGroup group;

    int ammo;

    protected PlayerAircraft Owner { get; private set; }

    public WeaponGroup Group => group;
    /// <summary>Of the mounted weapons. Null until the first one is mounted.</summary>
    public WeaponStats Stats { get; set; }
    public bool IsSelected { get; private set; }
    public virtual bool IsSelectable => true;
    public virtual bool IsGun => false;

    public int Ammo
    {
        get => ammo;
        protected set
        {
            ammo = Mathf.Max(0, value);
            AmmoChanged?.Invoke(ammo);
        }
    }

    public event Action<int> AmmoChanged;
    /// <summary>Something left the aircraft: its number, and the target or null. Not for bullets.</summary>
    public event Action<int, Combatant> Launched;
    /// <summary>A missile with that number exploded there.</summary>
    public event Action<int, Vector3> Exploded;

    // Copies of missiles that are flying, by number
    readonly Dictionary<int, MissileBase> copies = new();
    int launches;

    // The pause menu only stops the pilot on this computer
    protected bool CanOperate => Owner != null && Owner.HasPower && !(GameSession.IsPaused && Owner.IsLocal);

    public void Initialize(PlayerAircraft owner)
    {
        Owner = owner;
        Reload();
    }

    /// <summary>Counts what is mounted and sets Ammo to full.</summary>
    public abstract void Reload();

    public void SetSelected(bool selected)
    {
        if (IsSelected == selected) return;
        IsSelected = selected;
        if (!selected) OnDeselected();
    }

    protected virtual void OnDeselected() { }

    /// <summary>Repeats a launch by the original of this aircraft, which is on another computer.</summary>
    public virtual void LaunchCopy(int number, Combatant target) { }

    /// <summary>Where the original exploded. The copy may have ended up a little off, or already be gone.</summary>
    public void ExplodeCopy(int number, Vector3 position)
    {
        if (copies.Remove(number, out var missile) && missile != null) missile.ExplodeAt(position);
    }

    protected void ReportLaunch(Combatant target = null) => Launched?.Invoke(launches++, target);

    /// <summary>Launches a missile and tells the other computers about it, and later where it exploded.</summary>
    protected void LaunchMissile(MissileBase missile, Combatant target)
    {
        int number = launches;
        missile.Exploded += position => Exploded?.Invoke(number, position);
        missile.Launch(Owner.Combatant, target);
        ReportLaunch(target);
    }

    protected void LaunchMissileCopy(MissileBase missile, int number, Combatant target)
    {
        copies[number] = missile;
        missile.IsCopy = true;
        missile.Launch(Owner.Combatant, target);
    }

    protected void PlayEmptyClick() =>
        SoundSpawner.SpawnSound(transform.position, transform, Sfx.EmptyWeapon, 0, 0);
}
