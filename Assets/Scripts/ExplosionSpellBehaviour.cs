using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosionSpellBehaviour : MonoBehaviour
{
    public int damageAmount = 100;
    void Start()
    {
        StartCoroutine(CheckEnemiesInRange());
    }

    IEnumerator CheckEnemiesInRange()
    {
        yield return new WaitForSeconds(1f);
        Collider[] enemyCollidersInRange = Physics.OverlapSphere(transform.position, 3.5f, LayerMask.GetMask("Enemy"));
        foreach (Collider collider in enemyCollidersInRange)
        {
            HealthManager healthManager = collider.gameObject.GetComponent<HealthManager>();
            if (healthManager != null)
            {
                DamageData damageData = new DamageData(damageAmount, this.gameObject);
                healthManager.RemoveHealth(damageData);
            }
        }
    }
}
