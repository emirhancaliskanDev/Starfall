using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuButtonHandler : MonoBehaviour
{

    [SerializeField]RectTransform mainMenuTransform;
    [SerializeField]RectTransform settingsMenuTransform;

    #region buttons
    public void OnStartButton()
    {
        SceneManager.LoadScene(1);
    }

    public void OnSettingsButton()
    {
        OpenSettings();
    }

    public void OnBackSettingsButton()
    {
        CloseSettings();
    }

    public void OnExitButton()
    {
        Application.Quit();
    }

    #endregion

    void Start()
    {
        mainMenuTransform.gameObject.SetActive(true);
        settingsMenuTransform.gameObject.SetActive(false);
    }


    void OpenSettings()
    {
        mainMenuTransform.gameObject.SetActive(false);
        settingsMenuTransform.gameObject.SetActive(true);
    }

    void CloseSettings()
    {
        mainMenuTransform.gameObject.SetActive(true);
        settingsMenuTransform.gameObject.SetActive(false);
    }
}
