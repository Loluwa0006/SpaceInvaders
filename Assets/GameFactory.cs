using System.Collections.Generic;
using UnityEngine;

public class GameFactory : MonoBehaviour
{
    public static GameFactory Instance { set; get; }
    public enum ProjectileType
    {
        Basic,
        Fast,
        Explosive
    }

    public enum EnemyType
    {
        Basic,
        Fast,
        Tank
    }
    [SerializeField] BaseProjectile basicProjectile;
    [SerializeField] BaseEnemy basicEnemy;

    public void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        Instance = this;
    }
    public BaseProjectile CreateNewProjectile(ProjectileType type)
    {
        switch (type)
        {
            default:
                var bullet = Instantiate(basicProjectile);
                bullet.Initialize();
                return bullet;
        }
    }

    public List<BaseProjectile> CreateNewProjectiles(int numberOfProjectiles, ProjectileType type)
    {
        List<BaseProjectile> projectiles = new();
        for (int i = 0; i < numberOfProjectiles; i++)
        {
            projectiles.Add(CreateNewProjectile(type));
        }
        return projectiles;
    }

    public BaseEnemy CreateNewEnemy()
    {
        var enemy = Instantiate(basicEnemy);
        enemy.Initialize();
        enemy.enemyKilled.AddListener(WaveManager.Instance.OnEnemyKilled);
        if (ScoreManager.Instance != null)
        {
            enemy.enemyKilled.AddListener(ScoreManager.Instance.OnEnemyKilled);
        }
        else
        {
            Debug.LogWarning("Could not find score manager");
        }
        return enemy;
    }

    public List<BaseEnemy> CreateNewEnemies(int numberOfEnemies)
    {
        List<BaseEnemy> enemies = new();
        for (int i = 0; i < numberOfEnemies; i++)
        {
            enemies.Add(CreateNewEnemy());
        }
        return enemies;
    }

}
