using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Heavily WIP Main menu handler script
/// </summary>
public class MainMenu : MonoBehaviour
{
    void Start()
    {
        Cursor.lockState = CursorLockMode.Confined;
    }

    public void Play()
    {
        //SoundManager.Singleton.PlaySound(SoundManager.Sound.button);
        Debug.Log("Play pressed");
        SceneManager.LoadScene(1, LoadSceneMode.Single);
    }
    public void BackToMenu()
    {
        //SoundManager.Singleton.PlaySound(SoundManager.Sound.button);
        Debug.Log("Menu pressed");
        SceneManager.LoadScene(0, LoadSceneMode.Single);
        Time.timeScale = 1;
    }

    public void Settings()
    {
        //SoundManager.Singleton.PlaySound(SoundManager.Sound.button);
        GetComponent<Canvas>().enabled = false;
        GetComponent<GraphicRaycaster>().enabled = false;
        SettingsMenu.Singleton.Open(GetComponent<Canvas>());
        Debug.Log("Settings pressed");
    }

    public void Exit()
    {
        //SoundManager.Singleton.PlaySound(SoundManager.Sound.exit);
        Application.Quit();
    }


}
