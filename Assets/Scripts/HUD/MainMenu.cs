using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    

    private void Start() 
    {
        Time.timeScale = 1.0f;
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
}
