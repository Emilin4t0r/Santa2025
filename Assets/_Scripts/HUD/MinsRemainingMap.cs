using System.Collections;
using DG.Tweening;
using UnityEngine;

/// <summary>Big numbers in the sky for the last minutes.</summary>
public class MinsRemainingMap : MonoBehaviour
{
    const float ShowTime = 3f;

    public static MinsRemainingMap Instance { get; private set; }

    [Tooltip("The first one is for 1 minute, and so on.")]
    public Transform[] numbers;

    void Awake() => Instance = this;

    public void Show(int minutes)
    {
        if (minutes >= 1 && minutes <= numbers.Length) StartCoroutine(ShowNumber(numbers[minutes - 1]));
    }

    IEnumerator ShowNumber(Transform number)
    {
        number.gameObject.SetActive(true);
        number.localScale = Vector3.zero;
        number.DOScale(1, 1.5f).SetEase(Ease.OutExpo).SetLink(number.gameObject);
        yield return new WaitForSeconds(ShowTime);
        number.gameObject.SetActive(false);
    }
}
