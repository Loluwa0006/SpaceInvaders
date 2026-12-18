using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { set; get; }


    [SerializeField] int minEnemies = 3;
    [SerializeField] int maxEnemies = 8;
    [SerializeField] List<Transform> spawnPoints;

    public UnityEvent<BaseEnemy> enemyKilled = new();
    public UnityEvent waveCompleted = new();
    int enemiesRemaining = 0;

    public void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        Instance = this;
    }

    private void Start()
    {
        StartNewWave();
    }

    public void StartNewWave()
    {
        int enemiesPerWave = Random.Range(minEnemies, maxEnemies);
        for (int i = 0; i < enemiesPerWave; i++)
        {
            var spawnPoint = spawnPoints[i];
            var enemy = GameManager.Instance.GetNewEnemy(spawnPoint.position);
            enemy.Activate();
            enemy.transform.position = spawnPoint.position;
        }
        enemiesRemaining = enemiesPerWave;
    }

    public void OnEnemyKilled(BaseEnemy enemy)
    {
        enemiesRemaining--;
        if (enemiesRemaining == 0)
        {
            waveCompleted?.Invoke();
            StartNewWave();
        }
    }
 }
