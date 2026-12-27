using TMPro;

/// <summary>Health of the locked target, with a number.</summary>
public class BracketHealth : DamageBar
{
    TextMeshProUGUI label;

    protected override void OnValueShown(float percent)
    {
        if (label == null) label = GetComponentInChildren<TextMeshProUGUI>(true);
        label.text = percent.ToString("0") + "%";
    }
}
