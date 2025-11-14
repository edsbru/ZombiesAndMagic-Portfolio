using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class PlayerHealthManager : HealthManager
{
    [SerializeField] private DeathScreenManager deathScreenManager;
    public GameObject postProcessVolume;

    private void Awake()
    {
        if (deathScreenManager == null)
        {
            deathScreenManager = FindObjectOfType<DeathScreenManager>();
        }

        //Hide red vignette on game start
        postProcessVolume.SetActive(false);
    }

    public override void RemoveHealth(DamageData damage)
    {
        base.RemoveHealth(damage);
        TriggerVignetteEffect();
    }
    protected override void OnDeath()
    {
        deathScreenManager.OpenMenu();
    }

    private void TriggerVignetteEffect()
    {
        postProcessVolume.SetActive(true);
        StartCoroutine(ResetVignetteEffect());
    }

    private IEnumerator ResetVignetteEffect()
    {
        yield return new WaitForSeconds(0.5f);
        postProcessVolume.SetActive(false);
        Debug.Log("Reset viñeta");
    }
}