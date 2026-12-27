using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>Dropdown for one hardpoint. Its options come from the WeaponCatalog.</summary>
[RequireComponent(typeof(TMP_Dropdown))]
public class WeaponSelect : MonoBehaviour
{
    const string EmptyOption = "EMPTY";

    [SerializeField] Hardpoint hardpoint;
    [Tooltip("Where the camera goes while the dropdown is open.")]
    [SerializeField] Vector3 camCloseupPos, camCloseupRot;

    // Same order as the options. The first one is null, for an empty hardpoint.
    readonly List<WeaponDefinition> weapons = new() { null };
    LoadoutMenu menu;
    TMP_Dropdown dropdown;
    bool wasExpanded;

    void Start()
    {
        menu = GetComponentInParent<LoadoutMenu>();
        dropdown = GetComponent<TMP_Dropdown>();
        weapons.AddRange(menu.Catalog.ForSize(hardpoint.Size));

        dropdown.ClearOptions();
        dropdown.AddOptions(weapons.ConvertAll(w => w != null ? w.displayName : EmptyOption));
        dropdown.SetValueWithoutNotify(Mathf.Max(0, weapons.IndexOf(menu.Catalog.Find(menu.Loadout.Get(hardpoint.Id)))));
        dropdown.onValueChanged.AddListener(Choose);
    }

    void Update()
    {
        // The list closes in several ways: a choice, a click next to it, or Escape
        if (wasExpanded && !dropdown.IsExpanded) Close();
        wasExpanded = dropdown.IsExpanded;
    }

    void OnDisable()
    {
        if (wasExpanded) Close();
        wasExpanded = false;
    }

    public void Preview(int option)
    {
        menu.Preview(hardpoint, weapons[option]);
        menu.LookAtHardpoint(camCloseupPos, camCloseupRot);
    }

    public void EndPreview() => menu.EndPreview(hardpoint);

    void Choose(int option)
    {
        menu.Choose(hardpoint, weapons[option]);
        SoundSpawner.SpawnSound(transform.position, null, Sfx.SelectWeapon, 0, 0.2f);
    }

    void Close()
    {
        EndPreview();
        menu.LookAtAircraft();
    }
}
