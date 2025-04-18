using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    public TextMeshProUGUI scoreNum;
    public int score = 0;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }

    void Start()
    {
        scoreNum.text = score.ToString();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.KeypadPlus))
        {
            AddScore(100);
            Debug.Log("Debug: +100 points added");
        }
    }

    public void AddScore(int scoreToAdd)
    {
        score += scoreToAdd;
        scoreNum.text = score.ToString();
    }

    public void RemoveScore(int scoreToRemove) 
    {
        score -= scoreToRemove;
        if(score < 0) score = 0;
        scoreNum.text = score.ToString();
    }
}