using Unity.VisualScripting;
using UnityEngine;

public class MovementAudioControl : MonoBehaviour
{
    PlayerController playerController;
    AudioSource stepAudioSource;

    LayerMask ground;

    string surfaceType;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        playerController = GetComponent<PlayerController>();
    }
    private void Start()
    {
        stepAudioSource = GetComponentInChildren<AudioSource>();
        ground = LayerMask.GetMask("Ground");
    }


    void PlayMovementSound()
    {
        if (playerController.IsPlayerMoving() && !stepAudioSource.isPlaying 
            && surfaceType.Equals("Hard", System.StringComparison.OrdinalIgnoreCase))
        {
            stepAudioSource.Play();
        }
        if (!playerController.IsPlayerMoving() && stepAudioSource.isPlaying && !surfaceType.Equals("Hard", System.StringComparison.OrdinalIgnoreCase))
        {
            stepAudioSource.Stop();
        }
    }


    void DetectSurface()
    {
        Ray ray = new Ray(transform.position, -transform.up);
        if (Physics.Raycast(ray, out RaycastHit hitInfo, 50, ground))
        {
            if (hitInfo.collider.CompareTag("Hard") 
                || hitInfo.collider.CompareTag("Gravel")
                || hitInfo.collider.CompareTag("Grass"))
            {
                surfaceType = hitInfo.collider.tag;
            }
            else
            {
                surfaceType = "none";
            }
        }
    }
    private void FixedUpdate()
    {
        DetectSurface();
    }
    // Update is called once per frame
    void Update()
    {
        
        PlayMovementSound();
    }
}
