using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[ExecuteInEditMode]
public class PlayAudio : MonoBehaviour
{
    public static float fireVolume = 1.0f;
    //public static float idleVolume = 0.5f;
    [SerializeField] private bool PlayFireSound = false;
    
    private Animator animator;
    
    public AudioSource idleSource;
    public AudioSource fireSource;
    public AudioClip fireAudio;
    public AudioClip idleAudio;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        
    }

    private void PlayTurretFireSound()
    {
        if (PlayFireSound)
        {
            fireSource.PlayOneShot(fireAudio, fireVolume);
            PlayFireSound = false;
        }
    }
    
    public void PlayFireAudio()
    {
        fireSource.PlayOneShot(fireAudio, fireVolume);
    }
    
    
    // Update is called once per frame
    void Update()
    {
        PlayTurretFireSound();
    }
}
