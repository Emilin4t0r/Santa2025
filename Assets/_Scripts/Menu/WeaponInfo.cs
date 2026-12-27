using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Panel with the picture and the specs of a weapon.</summary>
public class WeaponInfo : MonoBehaviour
{
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI infoText;
    public Image infoImage;

    [Header("Empty hardpoint")]
    [SerializeField] string emptyTitle = "EMPTY";
    [SerializeField] string emptyDescription = "[NO WEAPON]";
    [SerializeField] Sprite emptySprite;

    /// <param name="weapon">Null for an empty hardpoint.</param>
    public void Show(WeaponDefinition weapon)
    {
        titleText.text = weapon != null ? weapon.displayName : emptyTitle;
        infoText.text = weapon != null ? weapon.description : emptyDescription;
        infoImage.sprite = weapon != null ? weapon.preview : emptySprite;
    }
}
