using UnityEngine;

/// <summary>One option in the open list of a WeaponSelect. Called by its EventTrigger.</summary>
public class DropdownItem : MonoBehaviour
{
    // Not cached in Awake: that runs before TMP_Dropdown puts the option into the list
    WeaponSelect Select => GetComponentInParent<WeaponSelect>();

    // The first sibling is the inactive template that TMP_Dropdown copies the options from
    public void OnHoverEnter() => Select.Preview(transform.GetSiblingIndex() - 1);

    public void OnHoverExit() => Select.EndPreview();
}
