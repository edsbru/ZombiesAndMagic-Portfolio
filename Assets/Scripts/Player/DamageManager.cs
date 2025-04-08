using System.Collections;
using UnityEngine;

public class DamageManager : MonoBehaviour
{
    //Ataques del player y de los zombies deberian tener este script
    [SerializeField] private int damageAmount;

    public void TryApplyDamage(GameObject gameObject)
    {
        HealthManager healthManager = gameObject.GetComponent<HealthManager>();
        if (healthManager == null)
        {
            return;
        }

        ApplyDamage(healthManager);
    }

    public void ApplyDamage(HealthManager healthManager)
    {
        if(healthManager.gameObject.layer.Equals(LayerMask.NameToLayer("Player")))
        {
            DamageIndicatorSpawner.SpawnDamageIndicator(this.transform.position, healthManager.transform);
        }
        healthManager.RemoveHealth(damageAmount);
    }
}