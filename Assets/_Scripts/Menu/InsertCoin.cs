using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Arcade attract screen in front of the main menu. Enter starts the menu.</summary>
public class InsertCoin : MonoBehaviour
{
    const float FadeTime = 3f;

    [Tooltip("Go straight to the menu, without the attract screen and the title.")]
    public bool skipIntro;
    public GameObject insertCoinText;
    public AudioSource music;
    public RawImage movieImg;
    public GameObject canvas;
    public GameObject menuMusicController;
    public float flashInterval = 0.5f;

    float nextTimeToFlash;
    bool leaving;

    void Start()
    {
        if (skipIntro) GameSession.SkipIntro = true;
        if (!GameSession.SkipIntro) return;
        menuMusicController.SetActive(true);
        canvas.SetActive(false);
    }

    void Update()
    {
        if (leaving) return;

        if (Input.GetKeyUp(KeyCode.KeypadEnter) || Input.GetKeyUp(KeyCode.Return))
        {
            StartCoroutine(FadeToMainMenu());
        }
        else if (Time.time > nextTimeToFlash)
        {
            nextTimeToFlash = Time.time + flashInterval;
            insertCoinText.SetActive(!insertCoinText.activeSelf);
        }
    }

    IEnumerator FadeToMainMenu()
    {
        leaving = true;
        insertCoinText.SetActive(false);
        menuMusicController.SetActive(true);
        StartCoroutine(music.FadeOutAndStop(FadeTime));
        movieImg.DOColor(new Color(0, 0, 0, 0), FadeTime).SetEase(Ease.Linear).SetLink(movieImg.gameObject);
        yield return new WaitForSeconds(FadeTime + 0.05f);
        SoundSpawner.SpawnSound(transform.position, menuMusicController.transform, Sfx.CoinInsert, 0, 0);
        canvas.SetActive(false);
    }
}
