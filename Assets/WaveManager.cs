using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { set; get; }


    [SerializeField] int enemiesPerWave = 5;
    [SerializeField] List<Transform> spawnPoints;

    public UnityEvent<BaseEnemy> enemyKilled = new();
    int enemiesRemaining = 0;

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
        for (int i = 0; i < enemiesPerWave; i++)
        {
            var spawnPoint = spawnPoints[i];
            var enemy = GameFactory.Instance.GetNewEnemy(spawnPoint.position);
        }
    }

    public void OnEnemyKilled()
    {

    }
 }
