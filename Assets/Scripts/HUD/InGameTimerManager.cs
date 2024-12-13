using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InGameTimerManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;
    float totalNumberSeconds = 0;
    
    void Start()
    {
        SetTime();
    }

    void Update()
    {
        totalNumberSeconds += Time.deltaTime;
        SetTime();
    }

    private void SetTime()
    {
        float minutes = totalNumberSeconds / 60;
        int minutesInt = Mathf.FloorToInt(minutes);
        string minutesString = minutesInt.ToString();

        if (minutesInt < 10)
        {
            minutesString = "0" + minutesString;
        }

        float seconds = totalNumberSeconds % 60f;
        int secondsInt = Mathf.CeilToInt(seconds);
        string secondsString = secondsInt.ToString();

        if (seconds < 10)
        {
            secondsString = "0" + secondsString;
        }
        else if(secondsInt >= 60)
        {
            secondsString = "0";
        }

        timerText.text = minutesString + ":" + secondsString;
    }
}
