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
    [SerializeField] int numberOfProjectiles = 100;
    [SerializeField] int numberOfEnemies = 50;
    [SerializeField] float basicProjectileSpeed = 10f;  


    public ObjectPool<BaseProjectile> projectilePool;
    public ObjectPool<BaseEnemy> enemyPool;


    public void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        Instance = this;
        projectilePool = CreateProjectilePool(ProjectileType.Basic, numberOfProjectiles, basicProjectileSpeed);
        enemyPool = CreateEnemyPool(numberOfEnemies);
    }
    ObjectPool<BaseProjectile> CreateProjectilePool(ProjectileType type,int numberOfProjectiles, float speed)
    {
        switch (type)
        {
            default:
                List<BaseProjectile> projectiles = new List<BaseProjectile>();
                for (int i = 0; i < numberOfProjectiles; i++)
                {
                    var bullet = Instantiate(basicProjectile);
                    bullet.Initialize(speed);
                    projectiles.Add(bullet);
                }
                var pool = new ObjectPool<BaseProjectile>();
                pool.AddToPool(projectiles);
                return pool;
        }
    }

    ObjectPool<BaseEnemy> CreateEnemyPool(int numberOfEnemies)
    {
        for (int i = 0; i < numberOfEnemies; i++)
        {
            var enemy = Instantiate(basicEnemy);
            enemyPool.AddToPool(enemy);
        }
        return enemyPool;
    }

    public BaseProjectile GetNewBullet(Vector2 spawnPos)
    {
        if (projectilePool.HasObjectsInPool())
        {
            var bullet = projectilePool.GetNewObject();
            bullet.gameObject.SetActive(true);
            return bullet;
        }
        return null;
    }

    public BaseEnemy GetNewEnemy(Vector2 spawnPos)
    {
        if (enemyPool.HasObjectsInPool())
        {
            var enemy = enemyPool.GetNewObject();
            return enemy;
        }
        return null;
    }

}
