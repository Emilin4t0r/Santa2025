using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Root of the Weapons prefab: the hardpoints and weapon systems of one aircraft.
/// The menu only uses it to show weapons. On an aircraft, Arm makes it usable.
/// </summary>
public class WeaponsRig : MonoBehaviour
{
    [SerializeField] WeaponCatalog catalog;

    readonly List<WeaponSystem> available = new();
    Hardpoint[] hardpoints;
    WeaponSystem[] systems;
    PlayerAircraft owner;

    public WeaponCatalog Catalog => catalog;
    public IReadOnlyList<Hardpoint> Hardpoints => hardpoints ??= GetComponentsInChildren<Hardpoint>(true);
    /// <summary>One for every group, in the same order on every aircraft.</summary>
    public IReadOnlyList<WeaponSystem> Systems => systems ??= GetComponentsInChildren<WeaponSystem>(true);

    /// <summary>Selectable systems that had at least one weapon at the start of the match, in HUD order.</summary>
    public IReadOnlyList<WeaponSystem> Available => available;
    public WeaponSystem Current { get; private set; }
    /// <summary>Position of Current in Available, or -1.</summary>
    public int CurrentIndex => available.IndexOf(Current);
    public Countermeasures Countermeasures { get; private set; }

    public event Action<WeaponSystem> CurrentChanged;

    /// <summary>Mounts a whole loadout. Unknown weapons and weapons of the wrong size are skipped.</summary>
    public void Equip(Loadout loadout)
    {
        foreach (var hardpoint in Hardpoints)
        {
            var weapon = catalog.Find(loadout?.Get(hardpoint.Id));
            if (weapon != null && weapon.size != hardpoint.Size) weapon = null;
            Mount(hardpoint, weapon);
        }
    }

    public void Mount(Hardpoint hardpoint, WeaponDefinition weapon)
    {
        if (weapon == null)
        {
            hardpoint.Clear();
            return;
        }
        var system = GetSystem(weapon.group);
        system.Stats = weapon.stats;
        hardpoint.Mount(weapon, system.transform);
    }

    /// <summary>Hands the mounted weapons to a pilot.</summary>
    public void Arm(PlayerAircraft pilot)
    {
        owner = pilot;
        Countermeasures = (Countermeasures)GetSystem(WeaponGroup.Countermeasures);
        available.Clear();
        foreach (var system in Systems)
        {
            system.Initialize(pilot);
            if (system.IsSelectable && system.Ammo > 0) available.Add(system);
        }
        available.Sort((a, b) => a.Group.CompareTo(b.Group));
        if (available.Count > 0) Select(0, silent: true);
    }

    /// <summary>Refills everything on the aircraft, flares included.</summary>
    public void RearmAll()
    {
        // Guns keep their barrels, but fired missiles and flares are gone and have to be mounted again
        foreach (var hardpoint in Hardpoints)
            if (hardpoint.Mounted != null && !GetSystem(hardpoint.Mounted.group).IsGun)
                Mount(hardpoint, hardpoint.Mounted);
        foreach (var system in Systems) system.Reload();
    }

    void Update()
    {
        if (owner == null || available.Count == 0) return;

        var input = owner.Input.Current;
        if (input.WeaponScroll != 0)
        {
            int index = available.IndexOf(Current) + input.WeaponScroll;
            Select((index + available.Count) % available.Count);
        }
        if (input.WeaponSlot >= 0 && input.WeaponSlot < available.Count)
            Select(input.WeaponSlot);
    }

    /// <summary>For copies, which select what their original has selected.</summary>
    public void SelectSilently(int index)
    {
        if (index >= 0 && index < available.Count && available[index] != Current) Select(index, silent: true);
    }

    void Select(int index, bool silent = false)
    {
        if (Current != null) Current.SetSelected(false);
        Current = available[index];
        Current.SetSelected(true);
        CurrentChanged?.Invoke(Current);
        if (!silent)
            SoundSpawner.SpawnSound(transform.position, transform, Sfx.SwitchWeapon, 0, 0.025f);
    }

    WeaponSystem GetSystem(WeaponGroup group)
    {
        foreach (var system in Systems)
            if (system.Group == group) return system;
        throw new InvalidOperationException($"{name} has no weapon system for {group}.");
    }
}
