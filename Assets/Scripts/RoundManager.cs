using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class RoundManager : MonoBehaviour
{
    [SerializeField] private List<Transform> spawnPoints;
    [SerializeField] private float roundEnemyAdditionRatio = 1.05f;
    [SerializeField] private float spawnPositionOffset = 1f;
    [SerializeField] private int initialNumberEnemies = 5;
    [SerializeField] private TextMeshProUGUI roundTextNumber;
    [SerializeField] private UpgradesMenuManager upgradesMenuManager;
    [SerializeField] private PlayerHealthManager playerHealthManager;
    [SerializeField] private WinScreenManager winScreenManager;

    private const int endOfRoundHealing = 25;
    [SerializeField] private int currentRound = 1;
    private int maxRound = 11;

    [SerializeField] private List<GameObject> enemyPrefabs;
    [SerializeField] private GameObject bossPrefab;

    private List<HealthManager> currentAliveEnemies = new List<HealthManager>();

    private int currentNumberEnemies = 5;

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
}
