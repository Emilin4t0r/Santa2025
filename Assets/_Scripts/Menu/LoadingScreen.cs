using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
    // Unity stops here until the scene is allowed to activate
    const float LoadedProgress = 0.9f;
    const float FullBar = 0.995f;

    public Image fillImg;
    public float fillSpeed = 3f;

    IEnumerator Start()
    {
        var operation = SceneManager.LoadSceneAsync(GameScenes.Gameplay);
        operation.allowSceneActivation = false;

        float fill = 0;
        while (operation.progress < LoadedProgress || fill < FullBar)
        {
            fill = Mathf.Lerp(fill, Mathf.Clamp01(operation.progress / LoadedProgress), Time.deltaTime * fillSpeed);
            fillImg.fillAmount = fill;
            yield return null;
        }
        operation.allowSceneActivation = true;
    }
}
