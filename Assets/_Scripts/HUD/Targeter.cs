using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Image in the middle of the HUD. Flashes while acquiring, steady while locked.</summary>
public class Targeter : MonoBehaviour
{
    Graphic image;
    Coroutine flashing;

    void Awake()
    {
        image = GetComponent<Graphic>();
        image.enabled = false;
    }

    // Coroutines die with the object, for example when the HUD mode changes
    void OnDisable() => flashing = null;

    public void Show(bool visible)
    {
        if (flashing != null) StopCoroutine(flashing);
        flashing = null;
        if (image != null) image.enabled = visible;
    }

    public void Flash(float duration, float interval)
    {
        Show(false);
        if (isActiveAndEnabled) flashing = StartCoroutine(FlashRoutine(duration, interval));
    }

    IEnumerator FlashRoutine(float duration, float interval)
    {
        var pause = new WaitForSeconds(interval);
        for (float end = Time.time + duration; Time.time < end;)
        {
            yield return pause;
            image.enabled = !image.enabled;
        }
        image.enabled = false;
        flashing = null;
    }
}
