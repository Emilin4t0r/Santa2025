using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>One weapon in the list on the HUD.</summary>
public class HUDWeapon : MonoBehaviour
{
    [SerializeField] WeaponGroup group;
    [Tooltip("Shown as the active weapon.")]
    public string id;
    public TextMeshProUGUI ammoText, hotkeyText;
    public Graphic wpnImg, bracketImg;
    [Tooltip("How visible weapons are that are not selected or empty.")]
    [SerializeField, Range(0, 1)] float dimmedAlpha = 0.25f;

    GameObject bracket;
    bool selected, empty;

    public WeaponGroup Group => group;

    public void SetSelected(bool value)
    {
        selected = value;
        Refresh();
    }

    public void SetAmmo(int ammo)
    {
        ammoText.text = ammo.ToString();
        empty = ammo <= 0;
        Refresh();
    }

    public void SetHotkey(int hotkey) => hotkeyText.text = hotkey.ToString();

    void Refresh()
    {
        if (bracket == null) bracket = transform.Find("SelectedImg").gameObject;
        bracket.SetActive(selected);
        float alpha = selected && !empty ? 1 : dimmedAlpha;
        ammoText.alpha = alpha;
        var color = wpnImg.color;
        color.a = alpha;
        wpnImg.color = color;
    }
}
