using UnityEngine;


[ExecuteInEditMode]
public class PlayAudio : MonoBehaviour
{
    public static float fireVolume = 1.0f;
    //public static float idleVolume = 0.5f;
    [SerializeField] private bool PlayFireSound = false;
    
    private Animator animator;
    
    private AudioSource idleSource;
    private AudioSource fireSource;
    private AudioClip fireAudio;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        animator = GetComponent<Animator>();

        idleSource = transform.Find("IdleSound").gameObject.GetComponent<AudioSource>();

        fireSource = transform.Find("FireSound").gameObject.GetComponent<AudioSource>();
        fireAudio = fireSource.clip;
    }

    private void PlayTurretFireSound()
    {
        if (PlayFireSound && fireAudio)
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
