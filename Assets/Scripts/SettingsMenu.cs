using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    public static SettingsMenu Singleton { get; private set; }
    public AudioMixer mixer;
    AudioMixerSnapshot mixerSnapshot;
    Canvas menuToGoBackTo = null;
    GameObject settingsGroup;
    HorizontalLayoutGroup[] settings;

    int minVolume = -60;
    int maxVolume = -1;


    private void Awake()
    {
        if (Singleton == null)
        {
            Singleton = this;
        }
        else Destroy(gameObject);

        settingsGroup = transform.GetChild(0).gameObject;
        mixerSnapshot = mixer.FindSnapshot("Balanced");

        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        settings = GetComponentsInChildren<HorizontalLayoutGroup>(true);
        mixerSnapshot.TransitionTo(0);
        foreach (var setting in settings)
        {
            Slider slider = setting.GetComponentInChildren<Slider>();
            if (slider != null)
            {
                mixer.GetFloat(setting.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text, out float currentVolume);
                slider.onValueChanged.AddListener((float value) => OnSliderValueChanged(setting.transform, value));
                slider.value = Mathf.InverseLerp(minVolume, maxVolume, currentVolume);
            }

        }

    }

    private void Update()
    {
        if (Keyboard.current.xKey.wasPressedThisFrame)
        {
            Open();
        }
        else if (Keyboard.current.tabKey.wasPressedThisFrame && settingsGroup.activeInHierarchy)
        {
            Close();
        }

    }

    void OnSliderValueChanged(Transform setting, float value)
    {

        Transform nameChild = setting.Find("Name");
        Transform valueChild = setting.Find("Value");
        TextMeshProUGUI parameterText;
        TextMeshProUGUI valueText = valueChild.GetComponent<TextMeshProUGUI>();
        string parameterName = null;
        if (nameChild != null && valueChild != null)
        {
            parameterText = nameChild.GetComponent<TextMeshProUGUI>();
            parameterName = parameterText.text;
            parameterName = parameterName.Trim();
        }
        if (parameterName != null)
        {
            float currentValue = 1;

            mixer.GetFloat(parameterName, out currentValue);
            Debug.Log($"Setting a value, current: {currentValue}, new: {currentValue * value}");
            float newValue = Mathf.Lerp(minVolume, maxVolume, value);

            if (newValue == minVolume) newValue = -80;
            if (mixer.SetFloat(parameterName, newValue))
            {
                if (newValue == -80)
                    valueText.text = $"Muted";
                else if (newValue == maxVolume)
                    valueText.text = $"Max";
                else
                {
                    valueText.text = $"{Mathf.Round(newValue)} dB";
                }
                Debug.Log("Parameter set successfully");
            }
        }
        else
        {
            Debug.Log("Setting parameter not found");
        }

    }

    public void Open(Canvas canvasComponentToGoBackTo)
    {
        Cursor.lockState = CursorLockMode.Confined;
        menuToGoBackTo = canvasComponentToGoBackTo;
        settingsGroup.SetActive(true);
        //transform.parent.GetComponent<Canvas>().enabled = true;
        //transform.parent.GetComponent<GraphicRaycaster>().enabled = true;
        InteractionController.menuOpen = true;
    }
    public void Open()
    {
        if (SceneManager.GetActiveScene().buildIndex == 1)
            if (GameManager.Singleton != null)
                GameManager.Singleton.LocalPlayer.Disable();
        Cursor.lockState = CursorLockMode.Confined;
        settingsGroup.SetActive(true);
        SoundManager.Singleton.PlaySound(SoundManager.Sound.interact);
        InteractionController.menuOpen = true;
    }

    public void Back()
    {
        if (SceneManager.GetActiveScene().buildIndex == 1)
        {
            Close();
        }
        settingsGroup.SetActive(false);
        if (menuToGoBackTo != null)
        {
            menuToGoBackTo.enabled = true;
            menuToGoBackTo.GetComponent<GraphicRaycaster>().enabled = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;

        }
        SoundManager.Singleton.PlaySound(SoundManager.Sound.exit);

    }
    public void Close()
    {
        if (GameManager.Singleton != null)
            GameManager.Singleton.LocalPlayer.Enable();
        settingsGroup.SetActive(false);
        SoundManager.Singleton.PlaySound(SoundManager.Sound.exit);
        InteractionController.menuOpen = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
