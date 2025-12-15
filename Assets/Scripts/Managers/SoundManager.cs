using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;
    public AudioSource masterAudioSource;
    public AudioMixer masterMixer;

    public GameObject emptyGameObject;
    private void Awake()
    {
        instance = this;

    }

    public void SetMusicVolume(float volume)
    {
        masterMixer.SetFloat("musicVolume", volume);
    }
    
    public void SetSFXVolume(float volume)
    {
        masterMixer.SetFloat("sfxVolume", volume);
    }

    public void PlaySFX(AudioClip soundToPlay, float pitchOffset = 0f)
    {
        if(!soundToPlay)
            return;

        float soundPitch =  1f + Random.Range(-pitchOffset, pitchOffset);

        GameObject spawnedObject = Instantiate(emptyGameObject);
        AudioSource audioSource = spawnedObject.AddComponent<AudioSource>();
        audioSource.outputAudioMixerGroup = masterMixer.FindMatchingGroups("SFX")[0];
        audioSource.pitch = soundPitch;
        audioSource.PlayOneShot(soundToPlay);

        Destroy(spawnedObject, soundToPlay.length);
    }
}
