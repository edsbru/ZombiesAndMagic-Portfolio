using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    public float attackRadius = 10f;
    Transform target;
    [SerializeField] private NavMeshAgent navMeshAgent;
    private void Start()
    {
        target = PlayerManager.instance.player.transform;
        navMeshAgent = this.GetComponent<NavMeshAgent>();
    }
    void Update()
    {
        float distance = Vector3.Distance(target.position, transform.position);
        navMeshAgent.SetDestination(target.position);
        if (distance <= navMeshAgent.stoppingDistance)
        {
            Debug.Log("Attack");
        }
    }
}
