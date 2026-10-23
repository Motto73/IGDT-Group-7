using UnityEngine;
using UnityEngine.InputSystem;


//[ExecuteInEditMode]
public class PlayAudio : MonoBehaviour
{

    public static float fireVolume = 1.0f;
    //public static float idleVolume = 0.5f;
    //[SerializeField] bool PlayFireSound = false;
    //[SerializeField] bool playTestSounds = false;
    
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
        if (fireAudio && fireSource && Keyboard.current.pKey.wasPressedThisFrame)
        {
            Debug.Log($"Playing test sound for {gameObject.name} at {fireSource.gameObject.transform.position}");
            fireSource.PlayOneShot(fireAudio, fireVolume);
            
        }
    }
    
    public void PlayFireAudio()
    {
        if (fireSource != null && fireAudio != null)
        {
            fireSource.PlayOneShot(fireAudio, fireVolume);
        }
        else
        {
            //Debug.LogWarning($"Turret fire sound object not found in children of {gameObject.name}");
        }
    }
    
    
    // Update is called once per frame
    void Update()
    {
        PlayTurretFireSound();
        
    }
}
