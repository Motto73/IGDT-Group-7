using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using System.Collections;
using System;


//[ExecuteInEditMode]
public class PlayAudio : MonoBehaviour
{
    [SerializeField] bool TestFiring = false;
    
    public float fireAudioSpeed = 1.0f;

    [Tooltip("Play sounds delay seconds from now")] 
    public float delay = 0;

    [SerializeField] bool useLocalVolumes;
    public static float fireVolume = 0.7f;
    [SerializeField] private float localFireVolume = 0.7f;
    public static float idleVolume = 0.3f;
    [SerializeField] private float localIdleVolume = 0.3f;
    //[SerializeField] bool PlayFireSound = false;
    //[SerializeField] bool playTestSounds = false;

    private Animator animator;
    [SerializeField] private string trigger;
    
    private AudioSource idleSource;
    private AudioSource fireSource;
    private AudioClip fireAudio;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();

        try
        {
            idleSource = transform.Find("IdleSound").gameObject.GetComponent<AudioSource>();

        }
        catch (NullReferenceException)
        {

        }

        if (idleSource != null)
        {
            idleSource.volume = idleVolume;
            idleSource.playOnAwake = true;
            idleSource.loop = true;

            if (useLocalVolumes)
            {
                idleSource.volume = localIdleVolume;
            }
            else
            {
                idleSource.volume = idleVolume;
            }
        }
        
        try
        {
            fireSource = transform.Find("FireSound").gameObject.GetComponent<AudioSource>();

        }
        catch (NullReferenceException)
        {

        }
        if (fireSource != null)
        {
            fireAudio = fireSource.clip;
            fireSource.pitch = fireAudioSpeed;
            fireSource.playOnAwake = false;

            if (useLocalVolumes)
            {
                fireSource.volume = localFireVolume;
            }
            else
            {
                fireSource.volume = fireVolume;
            }

        }

        


    }

    private void TestTurretFire()
    {
        animator.SetTrigger(trigger);
    }

    private void PlayTurretFireSound()
    {
        if (fireAudio && fireSource && Keyboard.current.pKey.wasPressedThisFrame)
        {
            Debug.Log($"Playing test sound for {gameObject.name} at {fireSource.gameObject.transform.position}");
            TestTurretFire();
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
        if (TestFiring)
        {
            PlayTurretFireSound();
        }

    }
}
