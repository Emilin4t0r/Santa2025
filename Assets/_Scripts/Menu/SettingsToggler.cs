using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Pause menu. Freezes time, except online: there the match goes on and only the controls stop.</summary>
public class SettingsToggler : MonoBehaviour
{
    public GameObject settingsMenu;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) ToggleSettingsMenu();
    }

    void OnDestroy() => SetPaused(false);

    public void ToggleSettingsMenu()
    {
        bool open = !settingsMenu.activeSelf;
        settingsMenu.SetActive(open);
        SetPaused(open);
        ShowCursor(open);
    }

    public void LoadMainMenu()
    {
        GameSession.SkipIntro = true;
        SetPaused(false);
        ShowCursor(true);
        if (OnlineSession.IsActive)
        {
            OnlineSession.Leave();
            return;
        }
        SceneManager.LoadScene(GameScenes.MainMenu);
    }

    static void SetPaused(bool paused)
    {
        GameSession.IsPaused = paused;
        if (paused && OnlineSession.IsActive) return;
        Time.timeScale = paused ? 0 : 1;
        AudioListener.pause = paused;
    }

    static void ShowCursor(bool visible)
    {
        Cursor.visible = visible;
        Cursor.lockState = visible ? CursorLockMode.None : CursorLockMode.Locked;
    }
}
