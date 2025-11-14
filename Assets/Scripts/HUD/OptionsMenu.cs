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

    //OptionsMenuValues
    public void SetMasterVolume(float value)
    {
        PlayerPrefs.SetFloat("Master Volume", value);
        SoundManager.instance.SetMasterVolume(value);
    }

    public void SetSensitivity(float value)
    {
        PlayerPrefs.SetFloat("Sensitivity", value);
        try
        {
            FindObjectOfType<MouseLook>().mouseSensitivity = value;
            Debug.Log(value);
        }
        catch { }
    }
}
