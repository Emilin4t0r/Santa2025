using System.Collections;
using UnityEngine;

/// <summary>Menu music. The title appears at the moment the entrance goes over into the loop.</summary>
public class MusicController : MonoBehaviour
{
    const double ScheduleAhead = 0.1;
    const double AnnounceBeforeLoop = 2;

    public AudioSource musicEntrance, musicLoop;
    public MainMenuController mmc;

    void Start()
    {
        if (GameSession.SkipIntro)
        {
            musicLoop.Play();
            mmc.ShowTitle(skipAnimation: true);
            return;
        }

        // Samples / frequency is more exact than clip.length
        double start = AudioSettings.dspTime + ScheduleAhead;
        double loopStart = start + (double)musicEntrance.clip.samples / musicEntrance.clip.frequency;
        musicEntrance.PlayScheduled(start);
        musicLoop.PlayScheduled(loopStart);
        StartCoroutine(ShowTitleAt(loopStart));
    }

    IEnumerator ShowTitleAt(double time)
    {
        while (AudioSettings.dspTime < time - AnnounceBeforeLoop) yield return null;
        SoundSpawner.SpawnSound(transform.position, null, Sfx.IntroAnnounce, 0, 0);
        while (AudioSettings.dspTime < time) yield return null;
        mmc.ShowTitle(skipAnimation: false);
    }

    public void FadeMainLoop() => StartCoroutine(musicLoop.FadeOutAndStop(1));
}
