using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class RoundManager : MonoBehaviour
{
    [Header("Enemies Info")]
    [SerializeField] private int currentRoundTotalEnemies = 2;
    [SerializeField] private int currentRoundSpawnedEnemies;
    [SerializeField] private int maxEnemiesPerSpawn = 2;
    private List<HealthManager> currentAliveEnemies = new List<HealthManager>();

    [Header("Spawn")]
    [SerializeField] private float spawnPositionOffset = 1f;
    [SerializeField] private List<Transform> spawnPoints;
    [SerializeField] private float timeBetweenSpawns = 1f;

    [Header("Script References")]
    [SerializeField] private UpgradesMenuManager upgradesMenuManager;
    [SerializeField] private PlayerHealthManager playerHealthManager;
    [SerializeField] private WinScreenManager winScreenManager;

    [Header("Round Info")]
    [SerializeField] private int currentRound = 1;
    [SerializeField] private int maxRound = 11;
    [SerializeField] private const int endOfRoundHealing = 25;
    [SerializeField] private float roundEnemyAdditionRatio = 1.05f;
    [SerializeField] private TextMeshProUGUI roundTextNumber;

    [Header("Prefabs")]
    [SerializeField] private List<GameObject> enemyPrefabs;
    [SerializeField] private GameObject bossPrefab;

    void Start()
    {
        StartSpawningEnemies();
    }

    private void StartSpawningEnemies()
    {
        currentRoundSpawnedEnemies = 0;

        if (currentRound == maxRound)
        {
            int randomSpawnPointIndex = Random.Range(0, spawnPoints.Count);
            SpawnEnemy(bossPrefab, spawnPoints[randomSpawnPointIndex]);
            currentRoundTotalEnemies = 1;
        }
        else
        {
            StartCoroutine(SpawnNextEnemy());
        }
    }

    private void SpawnEnemy(GameObject enemy, Transform spawnTransform)
    {
        Vector3 spawnPosition = spawnTransform.position;
        float randomX, randomZ;
        randomX = Random.Range(-spawnPositionOffset, spawnPositionOffset);
        randomZ = Random.Range(-spawnPositionOffset, spawnPositionOffset);
        spawnPosition += new Vector3(randomX, 0, randomZ);
        GameObject enemyTMP = Instantiate(enemy, spawnPosition, Quaternion.identity);
        HealthManager enemyHealthManager = enemyTMP.GetComponent<HealthManager>();
        currentAliveEnemies.Add(enemyHealthManager);
        enemyHealthManager.OnDeathEvent.AddListener(OnEnemyDeath);
        enemyTMP.transform.parent = GameObject.Find("-- Enemies --").transform;

        currentRoundSpawnedEnemies++;
    }


    private void TriggerNextRound()
    {
        float nextRoundEnemiesAmount = currentRoundTotalEnemies * roundEnemyAdditionRatio;
        currentRoundTotalEnemies = Mathf.CeilToInt(nextRoundEnemiesAmount);

        currentRound++;
        roundTextNumber.text = currentRound.ToString();
        if (currentRound < 4)
        {
            timeBetweenSpawns = 2f;
        }
        else if (currentRound < 8)
        {
            timeBetweenSpawns = 1f;
        }
        else if (currentRound < 12)
        {
            timeBetweenSpawns = 0.5f;
        }

        StartSpawningEnemies();

        upgradesMenuManager.OnClose.RemoveListener(TriggerNextRound);
    }

    private void OnEnemyDeath(HealthManager deadHealthManager)
    {
        currentAliveEnemies.Remove(deadHealthManager);

        if(currentRoundSpawnedEnemies != currentRoundTotalEnemies)
        {
            return;
        }

        if(currentAliveEnemies.Count > 0)
        {
            return;
        }

        if(currentRound == maxRound)
        {
            winScreenManager.OpenMenu();
            return;
        }

        playerHealthManager.AddHealth(endOfRoundHealing);
        upgradesMenuManager.OpenMenu();
        upgradesMenuManager.OnClose.AddListener(TriggerNextRound);
    }

    IEnumerator SpawnNextEnemy()
    {
        if(currentRoundSpawnedEnemies >= currentRoundTotalEnemies)
        {
            yield break;
        }

        int randomSpawnPointIndex = Random.Range(0, spawnPoints.Count);
        Transform spawnPointTransform = spawnPoints[randomSpawnPointIndex];
        for(int i = 0; i < maxEnemiesPerSpawn && currentRoundSpawnedEnemies < currentRoundTotalEnemies; i++)
        {
            int randomEnemyIndex = Random.Range(0, enemyPrefabs.Count);
            SpawnEnemy(enemyPrefabs[randomEnemyIndex], spawnPointTransform);
        }

        yield return new WaitForSeconds(timeBetweenSpawns);
        yield return SpawnNextEnemy();
    }
}