using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class HealthManager : MonoBehaviour
{
    public int currentHealth;
    public int maxHealth = 100;
    public UnityEvent<HealthManager> OnDeathEvent;

    private bool isDead = false;
    private bool canTakeDamage = true;
    private float timeBetweenDamage = 0.25f;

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
        if (canTakeDamage) { 
            currentHealth -= health;
            StartCoroutine(WaitTimeBetweenDamage());

            if (currentHealth <= 0)
            {
                isDead = true;
                OnDeathEvent.Invoke(this);

                OnDeath();

                //Debug.Log("I'm dead");
            }
        }
    }

    IEnumerator WaitTimeBetweenDamage()
    {
        canTakeDamage = false;
        yield return new WaitForSeconds(timeBetweenDamage);
        canTakeDamage = true;
    }

    protected virtual void OnDeath()
    {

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
