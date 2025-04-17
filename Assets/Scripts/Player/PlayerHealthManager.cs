using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class PlayerHealthManager : HealthManager
{
    [SerializeField] private DeathScreenManager deathScreenManager;
    public PostProcessVolume postProcessVolume;
    private Vignette vignetteEffect;
    private bool isVignetteActive = false;

    private void Awake()
    {
        if (deathScreenManager == null)
        {
            deathScreenManager = FindObjectOfType<DeathScreenManager>();
        }
    }
    private void Start()
    {
        if (postProcessVolume.profile.TryGetSettings(out vignetteEffect))
        {
            vignetteEffect.intensity.value = 0f;
        }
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
        if (vignetteEffect != null && !isVignetteActive)
        {
            isVignetteActive = true;

            vignetteEffect.intensity.value = 0.35f;
            vignetteEffect.color.value = Color.red;

            StartCoroutine(ResetVignetteEffect());
        }
    }

    private IEnumerator ResetVignetteEffect()
    {
        yield return new WaitForSeconds(0.5f);
        Debug.Log("Reset viñeta");
        vignetteEffect.intensity.value = 0f;
        isVignetteActive = false;
    }
}