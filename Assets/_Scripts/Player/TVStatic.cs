using System.Collections;
using UnityEngine;

public class TVStatic : MonoBehaviour
{
    const float Jitter = 0.2f;

    Transform image;
    Coroutine running;

    void Awake()
    {
        image = transform.GetChild(0);
        image.gameObject.SetActive(false);
    }

    public void Play(float duration)
    {
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(Run(duration));
    }

    IEnumerator Run(float duration)
    {
        image.gameObject.SetActive(true);
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            image.localPosition = new Vector3(Random.Range(-Jitter, Jitter), Random.Range(-Jitter, Jitter), 0);
            yield return null;
        }
        image.gameObject.SetActive(false);
        running = null;
    }
}
