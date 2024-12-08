using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthbarManager : MonoBehaviour
{
    public HealthManager playerHealthManager;
    public Slider slider;
    public TextMeshProUGUI healthText;

    private void Start()
    {
        SetUIHealthbarMax(playerHealthManager.maxHealth);
    }

    private void Update()
    {
        SetUIHealthbar(playerHealthManager.currentHealth);
    }

    public void SetUIHealthbar(int currentHealth)
    {
        slider.value = currentHealth;
        healthText.text = currentHealth.ToString();
    }

    public void SetUIHealthbarMax(int maxHealth) 
    {
        slider.maxValue = maxHealth;
        SetUIHealthbar(maxHealth);
    }
}
