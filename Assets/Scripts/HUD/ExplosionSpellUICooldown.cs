using UnityEngine;
using UnityEngine.UI;

public class ExplosionSpellUICooldown : MonoBehaviour
{
    public ExplosionSpellSpawner explosionSpellSpawner;
    public Image cooldownImage;

    void Update()
    {
        if (explosionSpellSpawner == null || cooldownImage == null)
            return;

        float totalCooldownTime = explosionSpellSpawner.spellCooldown;
        float currentCooldownTime = explosionSpellSpawner.CurrentCooldown;

        //Si termina cooldown
        if (currentCooldownTime <= 0f)
        {
            cooldownImage.color = Color.red;
            cooldownImage.fillAmount = 1f;
        }
        else
        {
            cooldownImage.color = Color.white;
            cooldownImage.fillAmount = 1f - currentCooldownTime / totalCooldownTime;
        }
    }
}
