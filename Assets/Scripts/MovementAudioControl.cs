using System.Collections;
using System.Collections.Generic;
using UnityEngine;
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

    //Sound options
    [SerializeField] float pitchRange = 0.25f;
    [SerializeField] float soundSpeed = 1.0f;
    public float stepVolume = 0.05f;
    [SerializeField] float volumeRange = 0.05f;
    
    
    float stepDelay = 0;
    int flip = 0;
    double nextStepTime = 0;
    bool waitingForSound = false;
    Vector3 lastPos;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        playerController = transform.parent.GetComponent<PlayerController>();
    }
    private void Start()
    {
        
        stepAudioSource = GetComponentInChildren<AudioSource>();
        //audioSources = GetComponentsInChildren<AudioSource>();
        mixer = stepAudioSource.outputAudioMixerGroup.audioMixer;
        mixer.SetFloat("StepPitch", soundSpeed);
        

        ground = LayerMask.GetMask("Ground");
    }
    private bool CheckMovement()
    {
        bool hasMoved = false;
        //Vector3 wrongPos = transform.position;
        Vector3 currentPos = transform.position;
        if (currentPos.x != lastPos.x && currentPos.z != lastPos.z)
        {
            hasMoved = true;
        }
        lastPos = transform.position;
        return hasMoved;
    }

    private void PlayMovementSound()
    {
        if (stepAudioSource.isPlaying)
        {
            return;
        }

        else if ((stepAudioSource == null || stepAudioSource.clip == null) || !playerController.IsPlayerMoving())
        {
            stepAudioSource.Stop();
            return;
        }
        
        //if (await playerController.IsPlayerMoving() && nextStepTime == 0 && stepAudioSource.clip != null)
        //{
        //    audioSources[flip].pitch = Random.Range(1 - pitchRange, 1 + pitchRange);
        //    audioSources[flip].PlayOneShot(stepAudioSource.clip);
        //    nextStepTime = AudioSettings.dspTime + stepDelay;
        //    Debug.Log($"Playing step sound {audioSources[flip].clip.name}");
        //}

        if (!waitingForSound)
        {
            stepAudioSource.pitch = Random.Range(1 - pitchRange, 1 + pitchRange);
            stepAudioSource.volume = Random.Range(stepVolume - volumeRange, stepVolume + volumeRange);

            if (!waitingForSound && stepDelay > 0)
            {
                waitingForSound = true;
                Debug.Log($"Playing step sound with await of {stepDelay}");
                //await Awaitable.WaitForSecondsAsync(stepDelay);

                stepAudioSource.PlayOneShot(stepAudioSource.clip);
                waitingForSound = false;
                
            }
            else if (!waitingForSound)
            {
                stepAudioSource.PlayOneShot(stepAudioSource.clip);
                //Debug.Log($"Playing step sound {stepAudioSource.clip.name}");
            }
        } 
    }


    private void DetectSurface()
    {
        if (!playerController.IsPlayerMoving())
        {
            return;
        }
        Vector3 offset = transform.forward;
        Vector3 startPos = transform.position + offset;

        Ray ray = new Ray(startPos, -transform.up);
        if (Physics.Raycast(ray, out RaycastHit hitInfo, 10, ground))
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
                    surfaceType = "Hard";
                    stepAudioSource.clip = hardStep;
                    break;
            }
            
        }
        
    }
    void FixedUpdate()
    {
        //CheckMovement();
        DetectSurface();
        PlayMovementSound();
    }
    
}
