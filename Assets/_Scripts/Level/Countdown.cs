using System.Collections;
using DG.Tweening;
using UnityEngine;

/// <summary>3-2-1 with explosions at the entrance. MatchController decides when the match really starts.</summary>
public class Countdown : MonoBehaviour
{
    const float VoiceDelay = 0.25f;

    public Transform[] numbers;
    public GameObject[] explosions;
    public float startDelay, timeBetweenNumbers;

    IEnumerator Start()
    {
        var step = new WaitForSeconds(timeBetweenNumbers);
        yield return MatchController.WaitForBegin();
        yield return new WaitForSeconds(startDelay);
        SoundSpawner.SpawnSound(transform.position, transform, Sfx.Countdown, 0, 0);
        yield return new WaitForSeconds(VoiceDelay);

        for (int i = numbers.Length - 1; i >= 0; i--)
        {
            StartCoroutine(ShowNumber(numbers[i]));
            explosions[numbers.Length - 1 - i].SetActive(true);
            if (i > 0) Helpers.ExplosionSound(transform.position);
            yield return step;
        }
        explosions[^1].SetActive(true);
        foreach (var explosion in explosions) Destroy(explosion, 7);
    }

    IEnumerator ShowNumber(Transform number)
    {
        number.gameObject.SetActive(true);
        number.localScale = Vector3.zero;
        number.DOScale(1, 1).SetEase(Ease.OutExpo).SetLink(number.gameObject);
        number.DOLocalRotate(new Vector3(0, -185, 0), timeBetweenNumbers).SetLink(number.gameObject);
        yield return new WaitForSeconds(timeBetweenNumbers);
        number.gameObject.SetActive(false);
    }
}
