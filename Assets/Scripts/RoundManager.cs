using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoundManager : MonoBehaviour
{
    [SerializeField] private List<Transform> spawnPoints;
    //[SerializeField] private float roundEndTimer = 60f;
    [SerializeField] private float roundEnemyAdditionRatio= 1.5f;
    [SerializeField] private float spawnPositionOffset = 1f;
    [SerializeField] private int initialNumberEnemies = 5;
    //private int currentRound = 1;

    [SerializeField] private List<GameObject> enemyPrefabs;

    private List<HealthManager> currentAliveEnemies = new List<HealthManager>();

    private int currentNumberEnemies = 5;

    void Start()
    {
        currentNumberEnemies = initialNumberEnemies;
        SpawnEnemies();
    }

    private void SpawnEnemies()
    {
        for (int i = 0; i < currentNumberEnemies; i++)
        {
            int randomSpawnPointIndex = Random.Range(0, spawnPoints.Count);
            int randomEnemyIndex = Random.Range(0, enemyPrefabs.Count);

            Vector3 spawnPosition = spawnPoints[randomSpawnPointIndex].position;
            float randomX, randomZ;
            randomX = Random.Range(-spawnPositionOffset, spawnPositionOffset);
            randomZ = Random.Range(-spawnPositionOffset, spawnPositionOffset);
            spawnPosition += new Vector3(randomX, 0, randomZ);
            GameObject enemy = Instantiate(enemyPrefabs[randomEnemyIndex], spawnPosition, Quaternion.identity);
            HealthManager enemyHealthManager = enemy.GetComponent<HealthManager>();
            currentAliveEnemies.Add(enemyHealthManager);
        }
    }

    private void OnRoundChange()
    {
        float numberEnemies = currentNumberEnemies * roundEnemyAdditionRatio;
        currentNumberEnemies *= Mathf.FloorToInt(numberEnemies);
    }
}
