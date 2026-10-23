using System.Collections;
using System.Collections.Generic;
using UnityEditor.Audio;
using UnityEngine;
using UnityEngine.Audio;

using UnityEngine.PlayerLoop;

using UnityEngine.Audio;

public class MovementAudioControl : MonoBehaviour
{
    PlayerController playerController;
    private AudioMixer mixer;

    AudioSource[] audioSources;
    AudioSource stepAudioSource;
    [SerializeField] AudioClip grassStep;
    [SerializeField] AudioClip gravelStep;
    [SerializeField] AudioClip hardStep;

    LayerMask ground;

    string surfaceType;
    [SerializeField] float pitchRange = 0.25f;
    [SerializeField] float soundSpeed = 1.0f;
    float stepDelay = 0;
    int flip = 0;
    double nextStepTime = 0;
    bool waitingForSound = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        playerController = GetComponent<PlayerController>();
    }
    private void Start()
    {
        
        stepAudioSource = GetComponentInChildren<AudioSource>();
        //audioSources = GetComponentsInChildren<AudioSource>();
        mixer = stepAudioSource.outputAudioMixerGroup.audioMixer;
        mixer.SetFloat("StepPitch", soundSpeed);

        ground = LayerMask.GetMask("Ground");
    }


    async Awaitable PlayMovementSound()
    {

        if (stepAudioSource == null || stepAudioSource.clip == null)
        {
            return;
        }
        //if (await playerController.IsPlayerMoving() && nextStepTime == 0 && stepAudioSource.clip != null)
        //{
        //    audioSources[flip].pitch = Random.Range(1 - pitchRange, 1 + pitchRange);
        //    audioSources[flip].PlayOneShot(stepAudioSource.clip);
        //    nextStepTime = AudioSettings.dspTime + stepDelay;
        //    Debug.Log($"Playing step sound {audioSources[flip].clip.name}");
        //}

        if (await playerController.IsPlayerMoving())
        {
            stepAudioSource.pitch = Random.Range(1 - pitchRange, 1 + pitchRange);
            if (stepAudioSource.isPlaying && !waitingForSound && stepDelay > 0)
            {
                waitingForSound = true;
                await Awaitable.WaitForSecondsAsync(stepDelay);
                
                stepAudioSource.PlayOneShot(stepAudioSource.clip);
                waitingForSound = false;
                Debug.Log($"Playing step sound with await of {stepDelay}");
                return;
            }
            if (!stepAudioSource.isPlaying && !waitingForSound)
            {
                stepAudioSource.Play();
                Debug.Log($"Playing step sound {stepAudioSource.clip.name}");
            }
        }
        else if (await playerController.IsPlayerMoving() == false)
        {
            stepAudioSource.Stop();
        }
            
        
        //else if (await playerController.IsPlayerMoving() == false)
        //{
        //    stepAudioSource.Stop();
        //}
        
    }


    async Awaitable DetectSurface()
    {
        Vector3 offset = transform.forward;
        Vector3 startPos = transform.position + offset;

        Ray ray = new Ray(startPos, -transform.up);
        if (Physics.Raycast(ray, out RaycastHit hitInfo, 10, ground) && await playerController.IsPlayerMoving())
        {
            Debug.DrawRay(startPos, -transform.up, Color.azure, 5);
            switch (hitInfo.collider.tag)
            {
                case "Grass":
                    surfaceType = "Grass";
                    stepAudioSource.clip = grassStep;
                    break;
                case "Gravel":
                    surfaceType = "Gravel";
                    stepAudioSource.clip = gravelStep;
                    break;
                case "Hard":
                    surfaceType = "Hard";
                    stepAudioSource.clip = hardStep;
                    break;
                default:
                    surfaceType = "None";
                    stepAudioSource.clip = hardStep;
                    break;
            }
            
        }
        
    }
    async Awaitable FixedUpdate()
    {
        
        await DetectSurface();
        await PlayMovementSound();
    }
    
}
