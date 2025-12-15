using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyHealthManager : HealthManager
{
    public int scoreOnDeath = 100;

    protected override void OnDeath()
    {
        GetComponent<EnemyController>().enabled = false;
        GetComponent<NavMeshAgent>().enabled = false;
        GetComponent<Animator>().enabled = false;
        Rigidbody mainRB = GetComponent<Rigidbody>();
        mainRB.isKinematic = false;
        mainRB.constraints = RigidbodyConstraints.None;
        //GetComponent<CapsuleCollider>().enabled = false;
        GetComponentInChildren<WeakPoint>().gameObject.SetActive(false);
        Rigidbody[] bodies = GetComponentsInChildren<Rigidbody>();
        foreach (Rigidbody b in bodies)
        {
            //b.AddForce(Vector3.up * 10f , ForceMode.Impulse);
            b.AddExplosionForce(10f, transform.position, 1.5f, 1.25f, ForceMode.Impulse);
        }

        Destroy(gameObject, 10f);

        ScoreManager.Instance.AddScore(scoreOnDeath);
    }
}