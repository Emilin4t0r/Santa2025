using TMPro;
using UnityEngine;

public class ScoreDisplay : MonoBehaviour
{
    TextMeshProUGUI label;

    void Start()
    {
        label = GetComponent<TextMeshProUGUI>();
        var pilot = GetComponentInParent<Combatant>();
        pilot.ScoreChanged += Show;
        Show(pilot.Score);
    }

    void Show(float score) => label.text = score.ToString("0");
}
