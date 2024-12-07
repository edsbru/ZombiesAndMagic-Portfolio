using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class HealthManager : MonoBehaviour
{
    private int currentHealth;
    [SerializeField] private int maxHealth = 100;
    public UnityEvent DeathEvent;

    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void RemoveHealth(int health)
    {
        if(isDead)
        {
            return;
        }

        currentHealth -= health;

        if (currentHealth <= 0)
        {
            isDead = true;
            DeathEvent.Invoke();
            Debug.Log("I'm dead");
        }
    }

    public void AddHealth(int health)
    {
        if (isDead)
        {
            return;
        }

        currentHealth += health;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }
}
