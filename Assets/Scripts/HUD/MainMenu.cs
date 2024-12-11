using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public Slider volumeSlider;
    public Slider sensitivitySlider;
    public TextMeshProUGUI volumeText;
    public TextMeshProUGUI sensitivityText;

    private void Start() 
    {
        Time.timeScale = 1.0f;
    }

    private void Update()
    {
        sensitivityText.text = sensitivitySlider.value.ToString("0");
        volumeText.text = volumeSlider.value.ToString("0");
    }
    //MenuButtons
    public void Play()
    {
        SceneManager.LoadScene(1);
    }

    public void BackToTitle()
    {
        SceneManager.LoadScene(0);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    //OptionsMenuValues
    public void SetVolume(float value)
    {
        PlayerPrefs.SetFloat("Volume", value);
    }
    public void SetSensitivity(float value)
    {
        PlayerPrefs.SetFloat("Sensitivity", value);
    }
}
