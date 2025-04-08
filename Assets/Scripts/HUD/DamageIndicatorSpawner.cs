using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DamageIndicatorSpawner : MonoBehaviour
{
    public GameObject damageIndicatorPrefab;

    public static DamageIndicatorSpawner Instance = null;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            return;
        }
        Destroy(gameObject);
    }

    public static void SpawnDamageIndicator(Vector3 damageOrigin, Transform playerTransform)
    {
        GameObject newIndicator = Instantiate(Instance.damageIndicatorPrefab, Instance.transform);
        
        Vector3 direction = damageOrigin - playerTransform.position; //x, z
        float angle = Vector3.SignedAngle(direction, playerTransform.forward, Vector3.up);

        newIndicator.transform.eulerAngles = new Vector3(0f, 0f, angle);
    }    
}