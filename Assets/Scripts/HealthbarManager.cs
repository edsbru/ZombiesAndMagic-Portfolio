using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthbarManager : MonoBehaviour
{
    HealthManager healthManager;
    public Slider slider;
    
    public void SetUIHealthbar(int healthAmount)
    {
        healthManager.currentHealth = healthAmount;
        slider.value = healthAmount;
    }

    public void SetUIHealthbarMax(int maxHealthAmount) 
    { 
        healthManager.maxHealth = maxHealthAmount;
        slider.maxValue = maxHealthAmount;
        slider.value = maxHealthAmount;
    }
}
