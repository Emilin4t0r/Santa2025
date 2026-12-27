using System;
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

    protected bool CanOperate => Owner != null && Owner.HasPower && !GameSession.IsPaused;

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

    protected void PlayEmptyClick() =>
        SoundSpawner.SpawnSound(transform.position, transform, Sfx.EmptyWeapon, 0, 0);
}
