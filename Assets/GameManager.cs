using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    
    public static GameManager Instance;

    [SerializeField] GameFactory gameFactory;
    [SerializeField] WaveManager waveManager;
    [SerializeField] int numberOfProjectiles = 100;
    [SerializeField] int numberOfEnemies = 50;
    [SerializeField] PlayerEntity playerEntity;

    [SerializeField] GameObject DeathScreen;

    public ObjectPool<BaseProjectile> projectilePool;
    public ObjectPool<BaseEnemy> enemyPool;




    private void Start()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        Instance = this;

        projectilePool = new ObjectPool<BaseProjectile>();
        projectilePool.AddToPool(gameFactory.CreateNewProjectiles(numberOfProjectiles, GameFactory.ProjectileType.Basic));

        enemyPool = new ObjectPool<BaseEnemy>();
        enemyPool.AddToPool(gameFactory.CreateNewEnemies(numberOfEnemies));
        DeathScreen.SetActive(false);

        waveManager.StartNewWave();
    }

    public BaseProjectile GetNewBullet(Vector2 spawnPos)
    {
        if (projectilePool.HasObjectsInPool())
        {
            var bullet = projectilePool.GetNewObject();
            bullet.Activate();
            return bullet;
        }
        return null;
    }

    public BaseEnemy GetNewEnemy(Vector2 spawnPos)
    {
        if (enemyPool.HasObjectsInPool())
        {
            var enemy = enemyPool.GetNewObject();
            enemy.Activate();
            return enemy;
        }
        return null;
    }

    public void OnGameOver()
    {
        DeathScreen.SetActive(true);
        Time.timeScale = 0.001f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene("GameScene");
    }
}
