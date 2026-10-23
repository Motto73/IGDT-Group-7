using UnityEngine;

public class MovementAudioControl : MonoBehaviour
{
    PlayerController playerController;
    AudioSource stepAudioSource;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        playerController = GetComponent<PlayerController>();
    }
    private void Start()
    {
        stepAudioSource = GetComponentInChildren<AudioSource>();
    }


    // Update is called once per frame
    void Update()
    {
        if (playerController.IsPlayerMoving() && !stepAudioSource.isPlaying)
        {
            stepAudioSource.Play();
        }
        else if (!playerController.IsPlayerMoving())
        {
            stepAudioSource.Stop();
        }
    }
}
