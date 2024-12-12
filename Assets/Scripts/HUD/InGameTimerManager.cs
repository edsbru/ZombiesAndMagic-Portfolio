using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InGameTimerManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;
    float totalNumberSeconds = 0;
    private int timerSeconds;
    private int timerMinutes;


    void Start()
    {
        SetTime(totalNumberSeconds);
    }

    void Update()
    {
        totalNumberSeconds += Time.deltaTime;
        SetTime(totalNumberSeconds);
    }

    private void SetTime(float numberSeconds)
    {
        int numberInt = Mathf.CeilToInt(numberSeconds);
        timerText.text = numberInt.ToString();
    }


}
