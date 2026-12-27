using UnityEngine;

/// <summary>Which system on the aircraft fires a weapon. One HUD slot per group.</summary>
public enum WeaponGroup { SingleGuns, ChainGuns, AirBurst, IRMissiles, RadarMissiles, SwarmMissiles, Countermeasures }

public enum HardpointSize { Small, Large }

/// <summary>
/// Everything there is to know about a weapon that can be put on a hardpoint.
/// To add a weapon: create one of these, fill it in, and add it to the WeaponCatalog.
/// </summary>
[CreateAssetMenu(menuName = "Santa/Weapon Definition")]
public class WeaponDefinition : ScriptableObject
{
    [Tooltip("Stable id used in saved and networked loadouts. Never change it after release.")]
    public string id;

    [Header("Menu")]
    public string displayName;
    [TextArea(4, 8)] public string description;
    public Sprite preview;

    [Header("Mounting")]
    public GameObject prefab;
    public WeaponGroup group;
    public HardpointSize size;
    [Tooltip("Extra rotation relative to the hardpoint.")]
    public Vector3 mountRotation;

    [Header("Balancing")]
    [Tooltip("Weapons of the same group have to share one.")]
    public WeaponStats stats;

    public bool IsOffensive => group != WeaponGroup.Countermeasures;
}
