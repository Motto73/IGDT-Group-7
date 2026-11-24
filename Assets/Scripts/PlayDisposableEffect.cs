using System;
using Unity.VisualScripting;
using UnityEngine;

public class PlayDisposableEffect : MonoBehaviour
{
    [SerializeField] private AudioClip _audioClip;
    [SerializeField] private bool customValues = false;
    [SerializeField] private float volume = 1;
    [SerializeField]private float pitch = 1;
    [SerializeField]private float spatBlend = 1;
    [SerializeField]private float minDist = 1;
    [SerializeField]private float maxDist = 10;
    [SerializeField] private int priority = 128;
    [SerializeField]private bool playOnAwake = false;
    [SerializeField]private bool useDelay = false;
    [SerializeField]private float delay;

    private void OnDestroy()
    {
        if (playOnAwake == false)
        {
            if (customValues == true)
            {
                SoundManager.PlayEffect(_audioClip, transform.position, volume, pitch, spatBlend, minDist, maxDist, priority);
            }
            else
            {
                SoundManager.PlayEffect(_audioClip, transform.position);
            }
        }
    }
    private async Awaitable Start()
    {
        if (playOnAwake == true)
        {
            if (useDelay == true)
            {
                await Awaitable.WaitForSecondsAsync(delay);
            }
            if (customValues == true)
            {
                SoundManager.PlayEffect(_audioClip, transform.position, volume, pitch, spatBlend, minDist, maxDist, priority);
            }
            else
            {
                SoundManager.PlayEffect(_audioClip, transform.position);
            }
        }
    }
    
}