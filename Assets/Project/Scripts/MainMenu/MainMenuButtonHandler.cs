using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuButtonHandler : MonoBehaviour
{
    public void OnStartButton()
    {
        SceneManager.LoadScene(1);
    }

    public void OnSettingsButton()
    {
        
    }

    public void OnExitButton()
    {
        Application.Quit();
    }
}
