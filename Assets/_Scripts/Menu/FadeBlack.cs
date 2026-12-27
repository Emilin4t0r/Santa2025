using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Fades an image to an alpha. An end value of 0 starts black and fades by itself.</summary>
public class FadeBlack : MonoBehaviour
{
    const float DestroyDelay = 10f;

    public float endValue, duration;
    public bool destroy;

    void Start()
    {
        if (endValue != 0) return;
        GetComponent<Image>().color = Color.black;
        DoFade();
    }

    public void DoFade()
    {
        GetComponent<Image>().DOFade(endValue, duration).SetLink(gameObject);
        if (destroy) Destroy(gameObject, DestroyDelay);
    }
}
