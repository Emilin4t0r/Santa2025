using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>Short messages to the local player.</summary>
public class Notifications : MonoBehaviour
{
    const float ShowTime = 3f;
    // The local player has nothing else to do then
    const float OwnDeathTime = 5f;

    static Notifications instance;

    TextMeshProUGUI label;
    Coroutine showing;

    void Awake()
    {
        instance = this;
        label = GetComponentInChildren<TextMeshProUGUI>(true);
    }

    /// <param name="attacker">Null for a crash.</param>
    public static void ShowOwnDeath(Combatant attacker, string weapon)
    {
        if (attacker == null) Show("- You crashed -", OwnDeathTime);
        else Show($"- {attacker.NameInMessages} shot you down -" + (string.IsNullOrEmpty(weapon) ? "" : $"\n{weapon}"), OwnDeathTime);
    }

    public static void Show(string message, float time = ShowTime)
    {
        if (instance == null) return;
        if (instance.showing != null) instance.StopCoroutine(instance.showing);
        instance.showing = instance.StartCoroutine(instance.ShowRoutine(message, time));
    }

    IEnumerator ShowRoutine(string message, float time)
    {
        label.text = message;
        label.enabled = true;
        yield return new WaitForSeconds(time);
        label.enabled = false;
        showing = null;
    }
}
