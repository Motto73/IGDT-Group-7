using Mono.Cecil.Cil;
using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEditor;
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

    public float coinVolume = 0.5f;
    public float buttonVolume = 0.1f;
    public float interactVolume = 0.1f;
    public float exitVolume = 0.1f;
    public float gunVolume = 0.2f;

    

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
    public AudioMixerGroup[] mixerGroups;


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

        InvokeRepeating(nameof(CleanAudioObjects), 15, 10);

        //mixerGroups = audioMixer.FindMatchingGroups("Master");

    }

    public static void PlayGunSound()
    {
        PlayEffect(Singleton.gunSound, Singleton.transform.position, Singleton.gunVolume, 1, 0, 0.4f, 4, 30);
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
                PlayEffect(coinSound, transform.position, coinVolume, 1, 0, priority: 80);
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
                PlayEffect(gunSound, transform.position, gunVolume, 1, 0, 0.4f, 4, 30);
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
    private bool CheckForChild(string name, out GameObject obj)
    {
        var child = transform.Find(name);

        if (child != null)
        {
            obj = child.gameObject;
            return true;
        }
        else
        {
            obj = null;
            return false;
        }

        
    }
    private static bool StringContains(string str, string subStr)
    {
        if (str.Contains(subStr, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    private static void SetMixerGroup(string soundName, AudioSource audio)
    {
        if (StringContains(soundName, "projectile"))
        {
            audio.outputAudioMixerGroup = Singleton.mixerGroups[1];
        }
        else if (StringContains(soundName, "fire"))
        {
            audio.outputAudioMixerGroup = Singleton.mixerGroups[0];
        }
        else if (StringContains(soundName, "fx"))
        {
            audio.outputAudioMixerGroup = Singleton.mixerGroups[2];
        }
        else if (StringContains(soundName, "enemy"))
        {
            audio.outputAudioMixerGroup = Singleton.mixerGroups[3];
        }
    }

    public static void PlayEffect(AudioClip clip, Vector3 location, float volume = 1, float pitch = 1, float spatBlend = 1, float minDist = 1f, float maxDist = 10f, int priority = 100)
    {
        if (Singleton.transform.childCount >= 50)
        {
            return;
        }
        GameObject obj;

        Singleton.CheckForChild(clip.name, out obj);
        if (obj == null)
        {
            obj = new GameObject(clip.name);
            obj.AddComponent<AudioSource>();
        }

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
        audioSource.priority = priority;

        SetMixerGroup(clip.name, audioSource);
        
        audioSource.PlayOneShot(clip, volume);
        //Destroy(obj, clip.length);
        
        
    }

    public void CleanAudioObjects()
    {
        AudioSource[] children = GetComponentsInChildren<AudioSource>();
        if (children.Length <= 2)
        {
            return;
        }
        List<GameObject> toBeDeleted = new List<GameObject>();
        foreach (var child in children)
        {
            if (child.gameObject.CompareTag("Soundtrack") || child.gameObject == gameObject)
            {
                continue;
            }
            if (child.isPlaying == false && child.gameObject.CompareTag("Soundtrack") == false)
            {
                toBeDeleted.Add(child.gameObject);
            }
            else
            {
                continue;
            }
        }
        Debug.Log($"Cleaning {toBeDeleted.Count} audio objects");
        for (int i = 0; i < toBeDeleted.Count; i++)
        {
            DestroyImmediate(toBeDeleted[i]);
            toBeDeleted.Remove(toBeDeleted[i]);
        }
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
