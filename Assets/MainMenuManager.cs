using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("Ralph"); //It loads a scene, keep in mind if youre gonna change my scene to something else then rename this
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}