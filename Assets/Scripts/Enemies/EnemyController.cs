using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    public float attackRadius = 10f;
    float timeBetweenAttacks = 1.5f;
    Transform target;
    private NavMeshAgent navMeshAgent;
    public Animator animator;
    private ZombieAttackHandler zombieAttackHandler;
    private bool attackCheck = false;

    private void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        zombieAttackHandler = GetComponent<ZombieAttackHandler>();
    }

    private void Start()
    {
        target = PlayerManager.instance.player.transform;
    }

    void Update()
    {
        float distance = Vector3.Distance(target.position, transform.position);
        navMeshAgent.SetDestination(target.position);

        if (attackCheck)
        {
            zombieAttackHandler.Attack();
        }

        float speed = navMeshAgent.velocity.magnitude;
        animator.SetFloat("Speed", speed);
        
    }


    public void ToggleAttackCheck() {

        if (!attackCheck)
        {
            attackCheck = true;
        }
        else
        {
            attackCheck = false;
        }


    }
    public void ToggleMovementCheck()
    {

        if (!navMeshAgent.isStopped)
        {
            navMeshAgent.isStopped = true;
        }
        else
        {
            navMeshAgent.isStopped = false;
        }


    }


}
