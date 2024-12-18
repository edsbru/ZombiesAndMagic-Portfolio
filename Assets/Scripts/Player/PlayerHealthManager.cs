using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class PlayerHealthManager : HealthManager
{
    public PostProcessVolume postProcessVolume;
    private Vignette vignetteEffect;
    private bool isVignetteActive = false;

    private void Start()
    {
        if (postProcessVolume.profile.TryGetSettings(out vignetteEffect))
        {
            vignetteEffect.intensity.value = 0f;
        }
    }
    protected override void OnDeath()
    {
        //Pantalla derrota con tiempo sobrevivido y botón al menu principal
    }

    IEnumerator TriggerVignetteEffect()
    {
        if (vignetteEffect != null && !isVignetteActive)
        {
            isVignetteActive = true;

            vignetteEffect.intensity.value = 0.35f;
            vignetteEffect.color.value = Color.red;

            yield return new WaitForSeconds(0.5f);

            vignetteEffect.intensity.value = 0f;
            isVignetteActive = false;
        }
    }
}
