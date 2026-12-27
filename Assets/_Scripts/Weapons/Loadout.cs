using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Which weapon is on which hardpoint, as plain ids. This is all that travels from the menu to
/// the match, and it converts to JSON for saving or sending.
/// </summary>
[Serializable]
public class Loadout
{
    [Serializable]
    public struct Slot
    {
        public string hardpoint;
        public string weapon;
    }

    [SerializeField] List<Slot> slots = new();

    public IReadOnlyList<Slot> Slots => slots;

    /// <summary>Weapon id on a hardpoint, or null if it is empty.</summary>
    public string Get(string hardpoint)
    {
        int i = slots.FindIndex(s => s.hardpoint == hardpoint);
        return i < 0 ? null : slots[i].weapon;
    }

    /// <summary>Null or empty clears the hardpoint.</summary>
    public void Set(string hardpoint, string weapon)
    {
        slots.RemoveAll(s => s.hardpoint == hardpoint);
        if (!string.IsNullOrEmpty(weapon))
            slots.Add(new Slot { hardpoint = hardpoint, weapon = weapon });
    }

    public bool HasOffensiveWeapon(WeaponCatalog catalog) =>
        slots.Exists(s => catalog.Find(s.weapon) is { } weapon && weapon.IsOffensive);

    public Loadout Clone() => FromJson(ToJson());
    public string ToJson() => JsonUtility.ToJson(this);
    public static Loadout FromJson(string json) => JsonUtility.FromJson<Loadout>(json);
}
