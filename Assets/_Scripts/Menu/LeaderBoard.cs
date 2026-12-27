using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;

/// <summary>Scoreboard scene: shows the table and lets the player enter a name.</summary>
public class LeaderBoard : MonoBehaviour
{
    public TMP_InputField userName;
    public TextMeshProUGUI score;
    public TMP_InputField display;
    public int maxEntries;
    public GameObject scoreControls;
    [SerializeField] LoadMainMenuFromReplay exit;
    [Tooltip("Seconds until everybody goes back to the lobby after an online match.")]
    [SerializeField] float onlineResultsTime = 12f;

    ScoreTable table;

    void Start()
    {
        table = ScoreTable.Load();
        Refresh();

        if (GameSession.OnlineResults != null)
        {
            StartCoroutine(ShowOnlineResults(GameSession.OnlineResults));
            return;
        }

        float newScore = GameSession.LastScore;
        score.text = Helpers.FormatSpaceIntoThousands(newScore);
        if (newScore > 0 && table.Accepts(newScore, maxEntries)) return;

        // Nothing to enter, so go back by itself
        scoreControls.SetActive(false);
        exit.LoadMainMenu();
    }

    /// <summary>Ranking of the match instead of the high scores. The host then takes everybody back to the lobby.</summary>
    IEnumerator ShowOnlineResults(PlayerResult[] results)
    {
        scoreControls.SetActive(false);
        score.text = Helpers.FormatSpaceIntoThousands(GameSession.LastScore);
        var text = new StringBuilder();
        for (int i = 0; i < results.Length; i++)
            text.Append(i + 1).Append(". ").Append(results[i].name).Append(" - ").Append(Helpers.FormatSpaceIntoThousands(results[i].score))
                .Append(" (").Append(results[i].kills).Append(results[i].kills == 1 ? " KILL)\n" : " KILLS)\n");
        display.text = text.ToString();

        yield return new WaitForSeconds(onlineResultsTime);
        if (OnlineSession.IsHost) OnlineSession.ReturnToLobby();
        else if (!OnlineSession.IsActive) exit.LoadMainMenu();
    }

    public void SubmitButton()
    {
        table.Add(userName.text.ToUpper(), GameSession.LastScore, maxEntries);
        table.Save();
        Refresh();

        GameSession.LastScore = 0;
        scoreControls.SetActive(false);
        score.gameObject.SetActive(false);
        SoundSpawner.SpawnSound(transform.position, transform, Sfx.MenuSelect);
    }

    void Refresh()
    {
        var text = new StringBuilder();
        foreach (var entry in table.Entries)
            text.Append(entry.name).Append(" - ").Append(Helpers.FormatSpaceIntoThousands(entry.score)).Append('\n');
        display.text = text.ToString();
    }
}
