using TMPro;
using UnityEngine;

/// <summary>Shows the match clock in the cockpit and announces the last minutes.</summary>
public class Timer : MonoBehaviour
{
    public TextMeshProUGUI text;

    MatchController match;
    int shownSeconds = -1;

    void Start()
    {
        match = MatchController.Instance;
        if (match != null) match.MinutesLeft += Announce;
    }

    void OnDestroy()
    {
        if (match != null) match.MinutesLeft -= Announce;
    }

    void Update()
    {
        if (match == null) return;
        int seconds = (int)match.TimeRemaining;
        if (seconds == shownSeconds) return;
        shownSeconds = seconds;
        text.text = $"{seconds / 60:00}:{seconds % 60:00}";
    }

    void Announce(int minutes)
    {
        Notifications.Show(minutes == 1 ? "- 1 minute remaining -" : $"- {minutes} minutes remaining -");
        SoundSpawner.SpawnSound(transform.position, null, minutes == 1 ? Sfx.OneMinute : Sfx.TwoMinutes, 0, 0);
        if (MinsRemainingMap.Instance != null) MinsRemainingMap.Instance.Show(minutes);
    }
}
