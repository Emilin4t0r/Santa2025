using UnityEngine;

/// <summary>A place on the aircraft where one weapon can be mounted.</summary>
public class Hardpoint : MonoBehaviour
{
    [Tooltip("Unique on the aircraft. Used in loadouts.")]
    [SerializeField] string id;
    [SerializeField] HardpointSize size;
    [Tooltip("Hide the fins of missiles while they are mounted here, because they would clip into the hull.")]
    [SerializeField] bool hideMissileFins;

    GameObject instance;

    public string Id => id;
    public HardpointSize Size => size;
    /// <summary>What is mounted, or null.</summary>
    public WeaponDefinition Mounted { get; private set; }

    /// <param name="weapon">Null leaves the hardpoint empty.</param>
    /// <param name="parent">The weapon system that will fire it.</param>
    public void Mount(WeaponDefinition weapon, Transform parent)
    {
        Clear();
        if (weapon == null) return;

        Mounted = weapon;
        var rotation = transform.rotation * Quaternion.Euler(weapon.mountRotation);
        instance = Instantiate(weapon.prefab, transform.position, rotation, parent);
        if (hideMissileFins)
            foreach (var missile in instance.GetComponentsInChildren<MissileBase>(true))
                missile.HideFins();
    }

    public void Clear()
    {
        Mounted = null;
        if (instance == null) return;
        // Destroy only takes effect at the end of the frame, so take it out of the weapon system first
        instance.SetActive(false);
        instance.transform.SetParent(null);
        Destroy(instance);
        instance = null;
    }
}
