using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    const float WarningTime = 3f;

    [SerializeField] GameObject baseMenu;
    [SerializeField] LoadoutMenu loadoutMenu;
    [SerializeField] MenuTurntable turntable;
    [SerializeField] LobbyMenu lobby;
    [Tooltip("Starts a single player match from the hangar.")]
    [SerializeField] GameObject startButton;
    public Image title, introBlackScreen;
    public GameObject settingsMenu, tutorial, noWeaponsWarning;
    public FadeBlack tutorialBlack;

    bool starting;

    void Start() => loadoutMenu.gameObject.SetActive(false);

    public void ShowTitle(bool skipAnimation)
    {
        title.gameObject.SetActive(!skipAnimation);
        if (!skipAnimation)
        {
            StartCoroutine(FadeTitle());
            return;
        }
        introBlackScreen.gameObject.SetActive(false);
        Cursor.visible = true;
    }

    IEnumerator FadeTitle()
    {
        yield return new WaitForSeconds(3f);
        title.DOColor(new Color(1, 1, 1, 0), 2f).SetEase(Ease.Linear).SetLink(title.gameObject);
        yield return new WaitForSeconds(2.05f);
        title.gameObject.SetActive(false);
        introBlackScreen.DOColor(new Color(0, 0, 0, 0), 1f).SetEase(Ease.Linear).SetLink(introBlackScreen.gameObject);
        turntable.spin = true;
        yield return new WaitForSeconds(1.05f);
        introBlackScreen.gameObject.SetActive(false);
        Cursor.visible = true;
    }

    public void SwitchSubMenus()
    {
        bool showLoadout = baseMenu.activeSelf;
        baseMenu.SetActive(!showLoadout);
        loadoutMenu.gameObject.SetActive(showLoadout);
        startButton.SetActive(!OnlineSession.IsActive);
        if (!showLoadout && OnlineSession.IsActive) lobby.Open();
    }

    public void ToggleSettingsMenu() => settingsMenu.SetActive(!settingsMenu.activeSelf);

    public void Quit() => Application.Quit();

    /// <summary>The tutorial comes before every match. TutorialBook calls StartGame at the end.</summary>
    public void OpenTutorial() =>
        StartCoroutine(loadoutMenu.HasOffensiveWeapon ? FadeToTutorial() : ShowNoWeaponsWarning());

    IEnumerator ShowNoWeaponsWarning()
    {
        noWeaponsWarning.SetActive(true);
        yield return new WaitForSeconds(WarningTime);
        noWeaponsWarning.SetActive(false);
    }

    IEnumerator FadeToTutorial()
    {
        tutorialBlack.DoFade();
        yield return new WaitForSeconds(1);
        tutorial.SetActive(true);
    }

    public void StartGame()
    {
        if (!starting) StartCoroutine(LoadGame());
    }

    IEnumerator LoadGame()
    {
        starting = true;
        GameSession.Loadout = loadoutMenu.Loadout.Clone();
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(GameScenes.LoadingScreen);
    }
}
