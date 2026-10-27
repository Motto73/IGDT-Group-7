using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using System.Collections;


//[ExecuteInEditMode]
public class PlayAudio : MonoBehaviour
{
    public float fireAudioSpeed = 1.0f;

    [Tooltip("Play sounds delay seconds from now")] 
    public float delay = 0;
    public static float fireVolume = 1.0f;
    //public static float idleVolume = 0.5f;
    //[SerializeField] bool PlayFireSound = false;
    //[SerializeField] bool playTestSounds = false;
    
    private Animator animator;
    
    private AudioSource idleSource;
    private AudioSource fireSource;
    private AudioClip fireAudio;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();

        idleSource = transform.Find("IdleSound").gameObject.GetComponent<AudioSource>();

        fireSource = transform.Find("FireSound").gameObject.GetComponent<AudioSource>();
        fireAudio = fireSource.clip;
        fireSource.pitch = fireAudioSpeed;
        
    }

    private void PlayTurretFireSound()
    {
        if (fireAudio && fireSource && Keyboard.current.pKey.wasPressedThisFrame)
        {
            Debug.Log($"Playing test sound for {gameObject.name} at {fireSource.gameObject.transform.position}");
            fireSource.PlayOneShot(fireAudio, fireVolume);
            
        }
    }
    private IEnumerator PlaySoundAfterDelay()
    {
        yield return new WaitForSeconds(delay);

        fireSource.PlayOneShot(fireAudio);
    }

    public void PlayFireAudio()
    {
        
        if (fireSource == null || fireAudio == null)
        {
            return;
        }
        if (delay > 0)
        {
            StartCoroutine(PlaySoundAfterDelay());
            return;
        } 
        if (delay <= 0)
        {
            fireSource.volume = 0.2f;
            fireSource.PlayOneShot(fireAudio);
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
