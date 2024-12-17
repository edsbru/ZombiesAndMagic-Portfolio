using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;
    public AudioSource masterAudioSource;
    public AudioSource bgmAudioSource;
    public AudioSource sfxAudioSource;

    public GameObject emptyGameObject;

    private void Awake()
    {
        instance = this;

        //generalAudioSource.clip
        //generalAudioSource.Play
        //generalAudioSource.PlayOneShot()
    }

    public void SetMasterVolume(float volume)
    {
        masterAudioSource.volume = volume;
    }
    public void SetBGMVolume(float volume)
    {
        bgmAudioSource.volume = volume;
    }
    public void SetSFXVolume(float volume)
    {
        sfxAudioSource.volume = volume;
    }

    public void PlaySFX(AudioClip soundToPlay, float pitchOffset = 0f)
    {
        float soundPitch =  1f + Random.Range(-pitchOffset, pitchOffset);

        GameObject spawnedObject = Instantiate(emptyGameObject);
        AudioSource audioSource = spawnedObject.AddComponent<AudioSource>();
        audioSource.pitch = soundPitch;
        audioSource.volume = sfxAudioSource.volume;
        audioSource.PlayOneShot(soundToPlay);
    }
}
