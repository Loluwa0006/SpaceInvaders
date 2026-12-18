using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using TMPro;

[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { private set; get; }


    [SerializeField] int minEnemies = 3;
    [SerializeField] int maxEnemies = 8;
    [SerializeField] List<Transform> spawnPoints;

    [SerializeField] TMP_Text waveTracker;

    public UnityEvent<BaseEnemy> enemyKilled = new();
    public UnityEvent waveCompleted = new();
    int enemiesRemaining = 0;

    int currentWave = 0;

    public void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        Instance = this;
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
        currentWave++;
        waveTracker.text = currentWave.ToString();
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
