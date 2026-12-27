using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Leaves the scoreboard.</summary>
public class LoadMainMenuFromReplay : MonoBehaviour
{
    const float FadeTime = 5f;

    public AudioSource music;
    public Image black;

    bool leaving;

    void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void LoadMainMenu()
    {
        if (leaving) return;
        leaving = true;
        StartCoroutine(FadeAndLoad());
    }

    IEnumerator FadeAndLoad()
    {
        GameSession.SkipIntro = true;
        StartCoroutine(music.FadeOutAndStop(FadeTime));
        black.DOFade(1, FadeTime).SetEase(Ease.InExpo).SetLink(black.gameObject);
        yield return new WaitForSeconds(FadeTime);
        SceneManager.LoadScene(GameScenes.MainMenu);
    }
}
