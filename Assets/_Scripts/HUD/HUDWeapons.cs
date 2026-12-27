using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>Shows the weapons this aircraft carries, in the order of their hotkeys.</summary>
public class HUDWeapons : MonoBehaviour
{
    const int SlotsOnLeftSide = 3;
    const float RightSideHotkeyX = 30f;

    [Tooltip("One for every weapon group.")]
    public List<HUDWeapon> weapons;
    public List<Transform> hudSlots;
    [SerializeField] TextMeshProUGUI activeWeaponText;

    WeaponsRig rig;

    void Start()
    {
        transform.localPosition += new Vector3(0, HUD.VerticalOffset, 0);
        rig = GetComponentInParent<PlayerAircraft>().Weapons;

        foreach (var weapon in weapons) weapon.gameObject.SetActive(false);
        for (int i = 0; i < rig.Available.Count; i++) Show(rig.Available[i], i);

        rig.CurrentChanged += ShowSelected;
        ShowSelected(rig.Current);
    }

    void Show(WeaponSystem system, int slot)
    {
        var weapon = weapons.Find(w => w.Group == system.Group);
        weapon.gameObject.SetActive(true);
        weapon.SetHotkey(slot + 1);
        weapon.transform.localPosition = hudSlots[slot].localPosition;
        if (slot >= SlotsOnLeftSide)
        {
            var hotkey = weapon.hotkeyText.transform;
            hotkey.localPosition = new Vector3(RightSideHotkeyX, hotkey.localPosition.y, hotkey.localPosition.z);
        }
        weapon.SetAmmo(system.Ammo);
        system.AmmoChanged += weapon.SetAmmo;
    }

    void ShowSelected(WeaponSystem current)
    {
        activeWeaponText.text = "";
        foreach (var weapon in weapons)
        {
            bool selected = current != null && weapon.Group == current.Group;
            weapon.SetSelected(selected);
            if (selected) activeWeaponText.text = weapon.id;
        }
    }
}
