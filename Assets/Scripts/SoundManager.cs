using Mono.Cecil.Cil;
using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

//[ExecuteInEditMode]
public class SoundManager : MonoBehaviour
{
    enum State
    {
        Playing,
        Waiting,
        Empty
    }

    public static SoundManager Singleton { get; private set; }

    State state;
    private AudioSource audioSource;
    [SerializeField] private AudioClip coinSound;
    [SerializeField] private AudioClip buttonSound;
    [SerializeField] private AudioClip interactSound;
    [SerializeField] private AudioClip exitSound;
    [SerializeField] private AudioClip gunSound;

    public static float coinVolume = 0.05f;
    public static float buttonVolume = 0.1f;
    public static float interactVolume = 0.1f;
    public static float exitVolume = 0.1f;
    public static float gunVolume = 0.2f;

    

    /// <summary>
    /// Set to 'true' to play sound
    /// </summary>
    public static bool playSound = false;

    /// <summary>
    /// Use "coin", "button", or "interact" to play those sounds
    /// </summary>
    public static string soundName = "";



    //private bool testSounds = false;
    public AudioMixer audioMixer;
    private AudioMixerGroup projectileGroup;


    private void Awake()
    {
        if (Singleton == null)
        {
            Singleton = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.spatialBlend = 0;
        audioSource.playOnAwake = false;

        projectileGroup = audioMixer.FindMatchingGroups("Projectiles")[0];

    }
   

    /// <summary>
    /// Use "coin", "button", or "interact" to play those sounds
    /// </summary>
    /// <param name="sound"></param>
    /// <returns></returns>
    private void PlaySound(string sound)
    {
        sound = sound.ToLower();

        if (audioSource.isPlaying)
        {
            state = State.Waiting;
        }
        
        switch (sound)
        {
            case "coin":
                state = State.Playing;
                audioSource.volume = coinVolume;
                audioSource.PlayOneShot(coinSound);
                playSound = false;
                break;
            case "button":
                state = State.Playing;
                audioSource.volume = buttonVolume;
                audioSource.PlayOneShot(buttonSound);
                playSound = false;
                break;
            case "interact":
                state = State.Playing;
                audioSource.volume = interactVolume;
                audioSource.PlayOneShot(interactSound);
                playSound = false;
                break;
            case "exit":
                state = State.Playing;
                audioSource.volume = exitVolume;
                audioSource.PlayOneShot(exitSound);
                playSound = false;
                break;
            case "gun":
                state = State.Playing;
                audioSource.volume = gunVolume;
                audioSource.PlayOneShot(gunSound);
                playSound = false;
                break;
            default:
                break;
        }
        if (!audioSource.isPlaying && state != State.Waiting)
        {
            state = State.Empty;
        }
    }
    public static void PlayEffect(AudioClip clip, Vector3 location, float volume = 1, float pitch = 1, float spatBlend = 1, float minDist = 1f, float maxDist = 10f)
    {
        if (Singleton.transform.childCount >= 50)
        {
            return;
        }

        GameObject obj = new GameObject(clip.name);
        obj.AddComponent<AudioSource>();
        
        obj.transform.position = location;
        obj.transform.parent = Singleton.transform;
        

        AudioSource audioSource = obj.GetComponent<AudioSource>();

        if (volume == 0)
        {
            volume = 1;
        }
        
        audioSource.volume = volume;
        audioSource.spatialBlend = spatBlend;
        audioSource.pitch = pitch;
        

        audioSource.outputAudioMixerGroup = Singleton.projectileGroup;
        
        audioSource.PlayOneShot(clip, volume);
        Destroy(obj, clip.length);
        
        
    }

    // Update is called once per frame
    async Awaitable Update()
    {
        if (playSound && !String.IsNullOrEmpty(soundName))
        {
            PlaySound(soundName);
        }
        
    }
}
