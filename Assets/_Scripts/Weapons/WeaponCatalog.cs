using System.Collections.Generic;
using UnityEngine;

/// <summary>Every weapon in the game. The order is the order shown in the menu.</summary>
[CreateAssetMenu(menuName = "Santa/Weapon Catalog")]
public class WeaponCatalog : ScriptableObject
{
    [SerializeField] List<WeaponDefinition> weapons = new();

    public IReadOnlyList<WeaponDefinition> Weapons => weapons;

    /// <summary>Returns null for an empty or unknown id.</summary>
    public WeaponDefinition Find(string id) =>
        string.IsNullOrEmpty(id) ? null : weapons.Find(w => w.id == id);

    public List<WeaponDefinition> ForSize(HardpointSize size) =>
        weapons.FindAll(w => w.size == size);
}
