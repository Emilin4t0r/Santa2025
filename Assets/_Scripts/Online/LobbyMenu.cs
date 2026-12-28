using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Window of the main menu to create or join a lobby, and to wait in it.</summary>
public class LobbyMenu : MonoBehaviour
{
    [SerializeField] MainMenuController menu;
    [SerializeField] MenuTurntable turntable;
    [SerializeField] GameObject window;
    [SerializeField] TextMeshProUGUI status;

    [Header("Before a lobby")]
    [SerializeField] GameObject connectPage;
    [SerializeField] TMP_InputField nameField, codeField;
    [SerializeField] Button hostButton, joinButton;

    [Header("In a lobby")]
    [SerializeField] GameObject lobbyPage;
    [SerializeField] TextMeshProUGUI codeText, playersText;
    [SerializeField] Button startButton;
    [Tooltip("Only the host can press it, the others see the state.")]
    [SerializeField] Button aiButton;
    [SerializeField] TextMeshProUGUI aiText;
    [Tooltip("Only for the host, like aiButton.")]
    [SerializeField] Button shorterButton, longerButton;
    [SerializeField] TextMeshProUGUI lengthText;

    bool starting;

    void Start()
    {
        nameField.characterLimit = OnlineSession.MaxNameLength;
        nameField.SetTextWithoutNotify(GameSession.PlayerName);
        nameField.onEndEdit.AddListener(SaveName);
        codeField.onValidateInput += (_, _, character) => char.ToUpperInvariant(character);

        // Back from an online match, or thrown out of one
        if (OnlineSession.IsActive || OnlineSession.Notice != null) Open();
        else Close();
    }

    void OnEnable() => OnlineSession.Changed += Refresh;
    void OnDisable() => OnlineSession.Changed -= Refresh;

    void SaveName(string text)
    {
        GameSession.PlayerName = OnlineSession.CleanName(text);
        nameField.SetTextWithoutNotify(GameSession.PlayerName);
    }

    public void Open()
    {
        window.SetActive(true);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        Refresh();
    }

    void Close() => window.SetActive(false);

    /// <summary>Leaves the lobby, or the window if there is none.</summary>
    public void Back()
    {
        if (OnlineSession.IsBusy) return;
        if (OnlineSession.IsActive) OnlineSession.Leave();
        else Close();
    }

    public void Host()
    {
        SaveName(nameField.text);
        _ = OnlineSession.HostAsync();
    }

    public void Join()
    {
        SaveName(nameField.text);
        if (!string.IsNullOrWhiteSpace(codeField.text)) _ = OnlineSession.JoinAsync(codeField.text);
    }

    public void CopyCode() => GUIUtility.systemCopyBuffer = OnlineSession.Code;

    /// <summary>To the hangar, while staying in the lobby. MainMenuController opens this window again afterwards.</summary>
    public void ChooseWeapons()
    {
        Close();
        menu.SwitchSubMenus();
        turntable.TogglePosition();
    }

    public void ToggleAI() => OnlineSession.SetAIEnemies(!OnlineSession.AIEnemies);

    public void MakeShorter() => OnlineSession.SetMatchMinutes(OnlineSession.MatchMinutes - 1);
    public void MakeLonger() => OnlineSession.SetMatchMinutes(OnlineSession.MatchMinutes + 1);

    public void StartMatch()
    {
        if (starting) return;
        starting = true;
        Refresh();
        OnlineSession.StartMatch();
    }

    void Refresh()
    {
        bool inLobby = OnlineSession.IsActive && !OnlineSession.IsBusy;
        connectPage.SetActive(!inLobby);
        lobbyPage.SetActive(inLobby);
        hostButton.interactable = joinButton.interactable = !OnlineSession.IsBusy;
        if (!inLobby)
        {
            status.text = OnlineSession.IsBusy ? "Connecting..." : OnlineSession.Notice ?? "";
            return;
        }

        codeText.text = OnlineSession.Code;
        var names = OnlineSession.GetPlayerNames();
        var text = new StringBuilder();
        for (int i = 0; i < OnlineSession.MaxPlayers; i++)
            text.Append(i + 1).Append(". ").Append(i < names.Count ? names[i] : "-").Append(i == 0 ? " (HOST)\n" : "\n");
        playersText.text = text.ToString();
        startButton.gameObject.SetActive(OnlineSession.IsHost);
        startButton.interactable = !starting;
        aiButton.interactable = OnlineSession.IsHost && !starting;
        aiText.text = OnlineSession.AIEnemies ? "AI ENEMIES: ON" : "AI ENEMIES: OFF";
        int minutes = OnlineSession.MatchMinutes;
        lengthText.text = $"{minutes} MIN";
        shorterButton.gameObject.SetActive(OnlineSession.IsHost);
        longerButton.gameObject.SetActive(OnlineSession.IsHost);
        shorterButton.interactable = !starting && minutes > GameSession.MinMatchMinutes;
        longerButton.interactable = !starting && minutes < GameSession.MaxMatchMinutes;
        status.text = starting ? "Starting..." : DescribeLastMatch() + (OnlineSession.IsHost ? "Give the code to your friends." : "The host starts the match.");
    }

    static string DescribeLastMatch()
    {
        var results = GameSession.OnlineResults;
        if (results == null || results.Length == 0) return "";
        return $"{results[0].name} won with {Helpers.FormatSpaceIntoThousands(results[0].score)} points.\n";
    }
}
