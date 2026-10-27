using UnityEngine;
using UnityEngine.UI;

public class ShopGUI : MonoBehaviour
{
    [SerializeField] private Button exitButton;

    private void Start()
    {
        exitButton.onClick.AddListener(Exit);
    }


    private void OnEnable()
    {
        OpenGUI();
    }

    private void OnDisable()
    {
        CloseGUI();
        InteractionController.menuOpen = false;
    }

    public void OpenGUI()
    {

        Cursor.lockState = CursorLockMode.None;
        GameManager.Singleton.LocalPlayer.Disable();
    }

    public void CloseGUI()
    {

        Cursor.lockState = CursorLockMode.Locked;
        GameManager.Singleton.LocalPlayer.Enable();
    }

    void Exit()
    {
        gameObject.SetActive(false);
        SoundManager.soundName = "exit";
        SoundManager.playSound = true;
        
    }
}
