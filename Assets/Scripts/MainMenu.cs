using Unity.VectorGraphics;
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
        Debug.Log("Play pressed");
        SceneManager.LoadScene(1, LoadSceneMode.Single);
    }
    public void BackToMenu()
    {
        Debug.Log("Menu pressed");
        SceneManager.LoadScene(0, LoadSceneMode.Single);
        Time.timeScale = 1;
    }

    public void Settings()
    {
        Debug.Log("Settings pressed");
    }

    public void Exit()
    {
        Application.Quit();
    }


}
