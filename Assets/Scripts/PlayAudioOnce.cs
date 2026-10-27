using UnityEngine;

public class PlayAudioOnce : MonoBehaviour
{
    AudioSource audioSource;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        float length = audioSource.clip.length;
        Destroy(gameObject, length);
    }
}
