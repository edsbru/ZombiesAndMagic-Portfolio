using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieAttackHandler : MonoBehaviour
{
    [SerializeField] private DamageManager damageDealer;

    [SerializeField] private float attackRadius;
    [SerializeField] private List<Transform> attackPoints;
    [SerializeField] private LayerMask playerLayerMask;
    [SerializeField] private Animator animator;

    public void Attack()
    {
        foreach (Transform attackPoint in attackPoints)
        {
            Collider[] collidersArray = Physics.OverlapSphere(attackPoint.position, attackRadius, playerLayerMask);

            foreach (Collider collider in collidersArray)
            {
                // Print the name of the GameObject overlapping the sphere
                Debug.Log(collider.gameObject.name);

                damageDealer.TryApplyDamage(collider.gameObject);
            }
        }
        
    }
}
