using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ZombieAttackHandler : MonoBehaviour
{
    [SerializeField] private int zombieBaseDamage;
    [SerializeField] private float attackRadius;
    [SerializeField] private List<Transform> attackPoints;
    [SerializeField] private LayerMask playerLayerMask;
    
    private DamageManager damageDealer;

    private void Awake()
    {
        damageDealer = GetComponent<DamageManager>();
        DamageData zombieDamage = new DamageData(zombieBaseDamage, this.gameObject);
        damageDealer.SetDamage(zombieDamage);
    }

    private void Start()
    {

    }

    public void Attack()
    {
        foreach (Transform attackPoint in attackPoints)
        {
            Collider[] collidersArray = Physics.OverlapSphere(attackPoint.position, attackRadius, playerLayerMask);
            foreach (Collider collider in collidersArray)
            {
                // Print the name of the GameObject overlapping the sphere
                damageDealer.TryApplyDamage(collider.gameObject);
            }
        }
    }

    private void OnDrawGizmos()
    {
        foreach (Transform attackPoint in attackPoints)
        {
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
        }
    }
}
