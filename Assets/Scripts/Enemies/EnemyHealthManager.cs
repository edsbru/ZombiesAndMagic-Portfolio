using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealthManager : HealthManager
{
    protected override void OnDeath()
    {
        Destroy(gameObject);

        ScoreManager.Instance.AddScore(100);
    }
}
