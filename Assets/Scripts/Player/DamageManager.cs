using System.Collections;
using UnityEngine;

public class DamageManager : MonoBehaviour
{
    private DamageData damageData;

    public void SetDamage(DamageData data)
    {
        damageData = data;
    }

    public DamageData GetDamageData() 
    { 
        return damageData; 
    }

    public void TryApplyDamage(GameObject target)
    {
        HealthManager healthManager = target.GetComponent<HealthManager>();
        if (healthManager == null) return;
        ApplyDamage(healthManager);
    }
    public void ApplyDamage(HealthManager healthManager)
    {
        if (healthManager.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            DamageIndicatorSpawner.SpawnDamageIndicator(this.transform.position, healthManager.transform);
        }
        healthManager.RemoveHealth(damageData);
    }
    public void ApplyDamage(HealthManager healthManager, DamageData customDamage)
    {
        if(healthManager.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            DamageIndicatorSpawner.SpawnDamageIndicator(this.transform.position, healthManager.transform);
        }
        healthManager.RemoveHealth(customDamage);
    }
}