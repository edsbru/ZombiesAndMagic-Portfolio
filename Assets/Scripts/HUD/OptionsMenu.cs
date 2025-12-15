using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OptionsMenu : MonoBehaviour
{
    //Convendría hacer otra clase
    public Slider sensitivitySlider;
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;

    private void OnEnable()
    {
        if(PlayerPrefs.HasKey("Sensitivity"))
        {
            float sens = PlayerPrefs.GetFloat("Sensitivity");
            sensitivitySlider.value = sens;
            SetSensitivity(sens);
        }
        if(PlayerPrefs.HasKey("Music Volume"))
        {
            float musicVol = PlayerPrefs.GetFloat("Music Volume");
            musicVolumeSlider.value = musicVol;
            SetMusicVolume(musicVol);
        }
        if(PlayerPrefs.HasKey("SFX Volume"))
        {
            float sfxVol = PlayerPrefs.GetFloat("SFX Volume");
            sfxVolumeSlider.value = sfxVol;
            SetSFXVolume(sfxVol);
        }
    }

    //OptionsMenuValues
    public void SetSFXVolume(float value)
    {
        PlayerPrefs.SetFloat("SFX Volume", value);
        SoundManager.instance.SetSFXVolume(value);
    }

    public void SetMusicVolume(float value)
    {
        PlayerPrefs.SetFloat("Music Volume", value);
        SoundManager.instance.SetMusicVolume(value);
    }

    public void SetSensitivity(float value)
    {
        PlayerPrefs.SetFloat("Sensitivity", value);
        try
        {
            FindFirstObjectByType<MouseLook>().mouseSensitivity = value;
        }
        catch { }
    }
}
