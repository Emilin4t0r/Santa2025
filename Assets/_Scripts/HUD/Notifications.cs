using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>Short messages to the local player.</summary>
public class Notifications : MonoBehaviour
{
    const float ShowTime = 3f;

    static Notifications instance;

    TextMeshProUGUI label;
    Coroutine showing;

    void Awake()
    {
        instance = this;
        label = GetComponentInChildren<TextMeshProUGUI>(true);
    }

    public static void Show(string message)
    {
        if (instance == null) return;
        if (instance.showing != null) instance.StopCoroutine(instance.showing);
        instance.showing = instance.StartCoroutine(instance.ShowRoutine(message));
    }

    IEnumerator ShowRoutine(string message)
    {
        label.text = message;
        label.enabled = true;
        yield return new WaitForSeconds(ShowTime);
        label.enabled = false;
        showing = null;
    }
}
