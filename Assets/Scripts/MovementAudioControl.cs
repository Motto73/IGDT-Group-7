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

    [SerializeField] float tolerance = 0.9f;
    
    
    float stepDelay = 0;
    bool playing;
    int flip = 0;
    float nextStepTime = 0;
    bool waitingForSound = false;
    Vector3 lastPos;

    private void Start()
    {
        playerController = transform.parent.GetComponent<PlayerController>();

        stepAudioSource = GetComponentInChildren<AudioSource>();
        stepAudioSource.clip = hardStep;

        mixer = stepAudioSource.outputAudioMixerGroup.audioMixer;
        mixer.SetFloat("StepPitch", soundSpeed);
        

        ground = LayerMask.GetMask("Ground");
    }

    void PlayMovementSound()
    {
        stepAudioSource.pitch = Random.Range(1 - pitchRange, 1 + pitchRange);
        stepAudioSource.volume = Random.Range(stepVolume - volumeRange, stepVolume + volumeRange);
        if (playerController.IsPlayerMoving(tolerance) == true && (stepAudioSource.isPlaying == true || playing == true))
        {
            return;
        }
        else if (playerController.IsPlayerMoving(tolerance) == false && (stepAudioSource.isPlaying == true || playing == true))
        {
            Debug.Log("Stop step sound");
            stepAudioSource.Stop();
            playing = false;
            return;
        }
        else if (playerController.IsPlayerMoving(tolerance) == false && (stepAudioSource.isPlaying == false || playing == false))
        {
            playing = false;
            return;
        }

        else if (playerController.IsPlayerMoving(tolerance) && (stepAudioSource.isPlaying == false || playing == false))
        {

            //stepAudioSource.volume = stepVolume;
            if(playerController.Grounded)
            {
                stepAudioSource.Play();
            }
            playing = true;
            Debug.Log($"Player step sound");
        }
        
    }

    /// <summary>
    /// Clip length divided by speed
    /// </summary>
    /// <param name="speed"></param>
    async Awaitable PlayTimed(float speed)
    {
        if (playerController.IsPlayerMoving(tolerance) == false && stepAudioSource.isPlaying)
        {
            //Debug.Log("Stop step sound");
            stepAudioSource.Stop();
            playing = false;
            return;
        }
        

        stepAudioSource.pitch = Random.Range(1 - pitchRange, 1 + pitchRange);
        stepAudioSource.volume = Random.Range(stepVolume - volumeRange, stepVolume + volumeRange);

        float length = stepAudioSource.clip.length / speed;
        float currentTime = Time.time;
        
        if (playerController.IsPlayerMoving(tolerance) && currentTime > nextStepTime && playerController.Grounded)
        {
            playing = true;
            stepAudioSource.PlayOneShot(hardStep);
            
            nextStepTime = Time.time + length;
            //Debug.Log($"Player step sound");
        }
    }

    private void DetectSurface(bool useDefaultSound)
    {
        if (!playerController.IsPlayerMoving(tolerance))
        {
            return;
        }
        if (!useDefaultSound)
        {
            Vector3 offset = transform.forward;
            Vector3 startPos = transform.position + offset;

            Ray ray = new Ray(startPos, -transform.up);
            if (Physics.Raycast(ray, out RaycastHit hitInfo, 10, ground))
            {
                //Debug.DrawRay(startPos, -transform.up, Color.azure, 5);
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
        
    }

    async Awaitable Update()
    {
        //CheckMovement();
        //DetectSurface(true);

        //PlayMovementSound();
        float mod = playerController.ChecVelocity();
        await PlayTimed(mod);
        
    }
    
}
