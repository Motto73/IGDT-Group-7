using UnityEngine;

[ExecuteInEditMode]
public class SoundManager : MonoBehaviour
{
    AudioSource audioSource;
    [SerializeField] private AudioClip coinSound;
    [SerializeField] private AudioClip buttonSound;

    public bool coin = false;
    public bool button = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.spatialBlend = 0;
    }

    void PlayCoinSound()
    {
        audioSource.PlayOneShot(coinSound);
    }
    void PlayButtonSound()
    {
        audioSource.PlayOneShot(buttonSound);
    }

    // Update is called once per frame
    void Update()
    {
        if (coin)
        {
            PlayCoinSound();
            coin = false;
        }
        if (button)
        {
            PlayButtonSound();
            button = false;
        }
    }
}
