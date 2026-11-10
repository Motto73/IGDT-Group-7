using UnityEngine;

public class PlayAudioOnDestroy : MonoBehaviour
{
    [SerializeField] private AudioClip _audioClip;
    [SerializeField] private float volume = 1;

    private void OnDestroy()
    {
        SoundManager.PlayEffect(_audioClip, transform.position, volume);
    }
}