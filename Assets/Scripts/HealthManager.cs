using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class HealthManager : MonoBehaviour
{
    public int currentHealth;
    public int maxHealth = 100;
    public AudioClip playerHitSound;
    public UnityEvent<HealthManager> OnDeathEvent;
    private bool isDead = false;
    private bool canTakeDamage = true;
    private float timeBetweenDamage = 0.25f;

    void Start()
    {
        currentHealth = maxHealth;
        
    }

    public virtual void RemoveHealth(int health)
    {
        if(isDead)
        {
            return;
        }
        if (canTakeDamage) { 
            currentHealth -= health;
            SoundManager.instance.PlaySFX(playerHitSound,0.1f);
            StartCoroutine(WaitTimeBetweenDamage());
            

            if (currentHealth <= 0)
            {
                isDead = true;
                OnDeathEvent.Invoke(this);

                OnDeath();
            }
        }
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

    IEnumerator WaitTimeBetweenDamage()
    {
        canTakeDamage = false;
        yield return new WaitForSeconds(timeBetweenDamage);
        canTakeDamage = true;
    }
}
