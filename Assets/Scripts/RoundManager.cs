using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class RoundManager : MonoBehaviour
{
    [Header("Enemies Info")]
    [SerializeField] private int initialNumberEnemies = 5;
    [SerializeField] private int currentNumberEnemies = 5;
    private List<HealthManager> currentAliveEnemies = new List<HealthManager>();

    [Header("Spawn")]
    [SerializeField] private float spawnPositionOffset = 1f;
    [SerializeField] private List<Transform> spawnPoints;
    [SerializeField] private float timeBetweenSpawns = 3f;
    [SerializeField] private bool canSpawnEnemies = true;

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
        currentNumberEnemies = initialNumberEnemies;
        SpawnEnemies();
    }

    private void SpawnEnemies()
    {
        if (currentRound == maxRound)
        {
            int randomSpawnPointIndex = Random.Range(0, spawnPoints.Count);
            SpawnEnemy(bossPrefab, randomSpawnPointIndex);
        }

        else
        {
            for (int i = 0; i < currentNumberEnemies; i++)
            {
                int randomSpawnPointIndex = Random.Range(0, spawnPoints.Count);
                int randomEnemyIndex = Random.Range(0, enemyPrefabs.Count);

                SpawnEnemy(enemyPrefabs[randomEnemyIndex], randomSpawnPointIndex);
               
            }
        }
    }

    private void SpawnEnemy(GameObject enemy, int spawnerIndex)
    {
        Vector3 spawnPosition = spawnPoints[spawnerIndex].position;
        float randomX, randomZ;
        randomX = Random.Range(-spawnPositionOffset, spawnPositionOffset);
        randomZ = Random.Range(-spawnPositionOffset, spawnPositionOffset);
        spawnPosition += new Vector3(randomX, 0, randomZ);
        GameObject enemyTMP = Instantiate(enemy, spawnPosition, Quaternion.identity);
        HealthManager enemyHealthManager = enemyTMP.GetComponent<HealthManager>();
        currentAliveEnemies.Add(enemyHealthManager);
        enemyHealthManager.OnDeathEvent.AddListener(OnEnemyDeath);
        enemyTMP.transform.parent = GameObject.Find("-- Enemies --").transform;
    }


    private void TriggerNextRound()
    {
        float numberEnemies = currentNumberEnemies * roundEnemyAdditionRatio;
        currentNumberEnemies *= Mathf.FloorToInt(numberEnemies);

        currentRound++;
        roundTextNumber.text = currentRound.ToString();

        SpawnEnemies();

        upgradesMenuManager.OnClose.RemoveListener(TriggerNextRound);
    }

    private void OnEnemyDeath(HealthManager deadHealthManager)
    {
        currentAliveEnemies.Remove(deadHealthManager);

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

    IEnumerator WaitTimeBetweenEnemySpawn()
    {
        canSpawnEnemies = false;
        yield return new WaitForSeconds(timeBetweenSpawns);
        canSpawnEnemies= true;
    }
}