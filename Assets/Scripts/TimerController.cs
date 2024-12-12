using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TimerController : MonoBehaviour
{
    public TimerController instance;

    public TextMeshProUGUI timeCounterText;

    private TimeSpan timePlayed;
    private bool isTimerActive;

    private float elapsedTime;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        timeCounterText.text = "00:00";
        isTimerActive = false;
        
        StartCoroutine(UpdateTimer());
    }

    public void StartTimer()
    {
        isTimerActive = true;
        elapsedTime = 0f;
    }

    public void StopTimer()
    {
        isTimerActive = false;
    }

    private IEnumerator UpdateTimer()
    {
        while (isTimerActive)
        {
            elapsedTime += Time.deltaTime;
            timePlayed = TimeSpan.FromSeconds(elapsedTime);
            string timePlayedText = timePlayed.ToString("mm':'ss");
            timeCounterText.text = timePlayedText;
        }
        yield return null;
    }
}
