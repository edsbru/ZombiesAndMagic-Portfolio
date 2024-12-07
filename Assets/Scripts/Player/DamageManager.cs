using System.Collections;
using UnityEngine;

public class DamageManager : MonoBehaviour
{
    [SerializeField] private int damageAmount = 5;

    public void TryApplyDamage(GameObject gameObject)
    {
        HealthManager healthManager = gameObject.GetComponent<HealthManager>();
        if(healthManager == null)
        {
            return;
        }

        healthManager.RemoveHealth(damageAmount);
    }
}