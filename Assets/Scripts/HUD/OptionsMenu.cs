using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OptionsMenu : MonoBehaviour
{
    //Convendría hacer otra clase
    public Slider sensitivitySlider;
    public Slider masterVolumeSlider;
    public Slider sfxVolumeSlider;
    public Slider bgmVolumeSlider;
    public TextMeshProUGUI sensitivityText;
    public TextMeshProUGUI masterVolumeText;
    public TextMeshProUGUI sfxVolumeText;
    public TextMeshProUGUI bgmVolumeText;

    private void Update()
    {
        sensitivityText.text = sensitivitySlider.value.ToString("0");
        masterVolumeText.text = masterVolumeSlider.value.ToString("0");
        sfxVolumeText.text = sfxVolumeSlider.value.ToString("0");
        bgmVolumeText.text = bgmVolumeSlider.value.ToString("0");
    }

    //OptionsMenuValues
    public void SetMasterVolume(float value)
    {
        PlayerPrefs.SetFloat("Master Volume", value);
        SoundManager.instance.SetMasterVolume(value);
    }

    public void SetMusicVolume(float value)
    {
        PlayerPrefs.SetFloat("BGM Volume", value);
        SoundManager.instance.SetBGMVolume(value);
    }

    public void SetEffectsVolume(float value)
    {
        PlayerPrefs.SetFloat("SFX Volume", value);
        SoundManager.instance.SetSFXVolume(value);
    }

    public void SetSensitivity(float value)
    {
        PlayerPrefs.SetFloat("Sensitivity", value);
    }
}
