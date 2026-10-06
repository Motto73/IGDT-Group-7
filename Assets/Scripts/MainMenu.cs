using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button btnPlay;
    [SerializeField] private Button btnSettings;
    [SerializeField] private Button btnQuit;
    void Start()
    {
        //btnPlay.onClick = Play;
    }

    public void Play()
    {
        Debug.Log("Play pressed");
        SceneManager.LoadScene(1, LoadSceneMode.Single);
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
