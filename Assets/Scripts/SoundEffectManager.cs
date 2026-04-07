using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SoundEffectManager : MonoBehaviour
{

    private static SoundEffectManager Instance;

    private static AudioSource randomPitchAudioSource;
    private static AudioSource audioSource;
    private static AudioSource voiceAudioSource;
    private static SoundLibrary sfxLibrary;

    [SerializeField] private Slider sfxSlider;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            audioSource = GetComponent<AudioSource>();  
            sfxLibrary = GetComponent<SoundLibrary>();
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public static void Play(string soundName)
    {
        AudioClip audioClip = sfxLibrary.GetRandomClip(soundName);

        if (audioClip != null)
        {
            audioSource.PlayOneShot(audioClip);
        } 
    }
    //public static void PlayVoice(AudioClip audioclip, float pitch = 1f)
    //{
    //    voiceAudioSource.pitch = pitch;
    //    voiceAudioSource.PlayOneShot(audioclip);
    //}

    void Start()
    {
        sfxSlider.onValueChanged.AddListener(delegate { OnValueChanged(); });
    }

    public static void SetVolume(float volume)
    {
        audioSource.volume = volume;
        randomPitchAudioSource.volume = volume;
        voiceAudioSource.volume = volume;
    }

    public void OnValueChanged()
    {
        SetVolume(sfxSlider.value);
    }

    //public void PlaySound3D(AudioClip clip, Vector3 pos)
    //{
    //    if (clip != null)
    //    {
    //        AudioSource.PlayClipAtPoint(clip, pos);
    //    }
    //}

    //public void PlaySound3D(string soundName, Vector3 pos)
    //{
    //    PlaySound3D(sfxLibrary.GetRandomClip(soundName), pos);
    //}

    //public void PlaySound2D(string soundName)
    //{
    //    audioSource.PlayOneShot(sfxLibrary.GetRandomClip(soundName));
    //}
}

