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

    ScoreTable table;

    void Start()
    {
        table = ScoreTable.Load();
        Refresh();

        float newScore = GameSession.LastScore;
        score.text = Helpers.FormatSpaceIntoThousands(newScore);
        if (newScore > 0 && table.Accepts(newScore, maxEntries)) return;

        // Nothing to enter, so go back by itself
        scoreControls.SetActive(false);
        exit.LoadMainMenu();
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
