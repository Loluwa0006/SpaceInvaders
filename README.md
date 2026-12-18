Used object pool, State Machine, Base State script from previous GDW game.

```
Singleton:

The game uses a game manager singleton for controlling game flow:

using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    
    public static GameManager Instance;

    [SerializeField] GameFactory gameFactory;
    [SerializeField] int numberOfProjectiles = 100;
    [SerializeField] int numberOfEnemies = 50;
    [SerializeField] PlayerEntity playerEntity;

    [SerializeField] GameObject DeathScreen;

    public ObjectPool<BaseProjectile> projectilePool;
    public ObjectPool<BaseEnemy> enemyPool;




    private void Awake()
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
        SceneManager.LoadScene("GameScene");
    }
}
```
I used this solution because many different scripts required having access to different entites, so I created a centralized location for things like the wave manager to get a reference to a new enemy

The singleton uses a public static variable so that any script is capable of getting a reference to it at any given point. If another instance of the singleton is found for whatever reason, the new one is destroyed so that the current game data persists.

For the factory, I created an class capable of spawning the game entities.

```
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
        enemy.enemyKilled.AddListener(ScoreManager.Instance.OnEnemyKilled);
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
```

The factory is capable of creating either individual entities or a list of them. In the future, if there was something like a boss, where only one entity would be created, the single spawn would allow for functionality to create a specfic type of entity.
The list spawn is used by the game manager to fill up its object pool without having to create additional code in the game manager to handle spawning. All the game manager needs to do is to request X amount of enemies in a single line of code.
The factory holds references to specific game object prefabs for bullets, and chooses between them based on a provided type by the request via a switch statement.

Object pooling is used in the game manager as well. This is done to maintain performance as there could be a large amount of enemies and projectiles on the screen at any given moment. Utlizing an object pool allows for chunking, helping to maintain performance through spitial memory access as well as preventing large amounts of enemies and bullets from being destroyed every frame.

```
using System.Collections.Generic;
using UnityEngine.UIElements;

public class ObjectPool<T> where T : class
{
    Queue<T> pool = new();

    public void AddToPool(T objType)
    {
        pool.Enqueue(objType);
    }

    public void AddToPool(List<T> objTypes)
    {
        foreach (var objType in objTypes)
        {
            pool.Enqueue(objType);
        }
    }
    public T GetNewObject()
    {
        var nextObject = pool.Dequeue();
        pool.Enqueue(nextObject);
        return nextObject;
    }

    public List<T> GetNewObjects(int count)
    {
        List<T> newObjects = new ();
        for (int i = 0; i < count; i++)
        {
            if (pool.Count > 0)
            {
                newObjects.Add(pool.Dequeue());
            }
            else
            {
                break;
            }
        }
        return newObjects;
    }
    public T PeekNextObject()
    {
        return pool.Peek();
    }

    public bool HasObjectsInPool()
    {
        return pool.Count > 0;
    }

    public int GetNumberOfObjectsInPool()
    {
        return pool.Count;
    }
    public bool HasObjectInPool(T objType)
    {
        return pool.Contains(objType);
    }

    public void Clear(bool destroyObjects = false)
    {
        if (destroyObjects)
        {
            foreach (var obj in pool)
            {
                if (obj is UnityEngine.Object unityObj)
                {
                    UnityEngine.Object.Destroy(unityObj);
                }
            }
        }
        pool.Clear();
    }   
    public override bool Equals(object obj)
    {
        if (obj is ObjectPool<T> otherPool)
        {
            return pool.Equals(otherPool.pool);
        }
        return false;
    }

    public static bool operator ==(ObjectPool<T> a, ObjectPool<T> b)
    {
        return a.pool.Equals(b.pool);
    }

    public static bool operator !=(ObjectPool<T> a, ObjectPool<T> b)
    {
        return !a.pool.Equals(b.pool);
    }

    public override int GetHashCode()
    {
        return base.GetHashCode();
    }
}
```

The object pool uses a queue system so that the the object requested is the one that hasn't been in use for the longest time, helping to prevent cases where a bullet or an enemy that should still exists gets replaced over one that isn't in use.

For dirty flag, I used it in the player combat state:
```
using UnityEngine;

public class PlayerCombatState : BaseState
{
    [SerializeField] PlayerEntity playerEntity;
    [SerializeField] float movementSpeed = 5f;

    [SerializeField] float fireCooldown = 0.2f;
    float movementInput = 0;

    bool movementChanged = false;

    float cooldownTracker = 0.0f;
    public override void Process()
    {
        float newMovementInput = Input.GetAxisRaw("Horizontal");
        if (newMovementInput != movementInput)
        {
            movementChanged = true;
            movementInput = newMovementInput;
        }
        cooldownTracker = Mathf.MoveTowards(cooldownTracker, 0.0f, Time.deltaTime);
    }

    public override void PhysicsProcess()
    {
        if (movementChanged)
        {
            //lateral movement only
            playerEntity.rigidBody.linearVelocity = new Vector2(movementInput * movementSpeed, 0);
            movementChanged = false;
        }
        if (Input.GetKey(KeyCode.Space) && cooldownTracker <= 0.01f)
        {
            var bullet = GameManager.Instance.GetNewBullet(playerEntity.transform.position);
            bullet.transform.position = playerEntity.transform.position;
            cooldownTracker = fireCooldown;
        }
    }
}

```

This prevents the game from changing the rigid body's velocity every frame, only altering it when the player has actually inputted something different from what they did last frame, making the game more performant. This is done by comparing the last stored movement input to the current one, and setting a boolean movementChanged to the result of that check. Only if it is true will the player's velocity change, and once the movement input has been applied, the cache is no longer out of date and the boolean is set to false again to prevent further updates.

For Observer, I used the score manager:

```
using TMPro;
using UnityEngine;
using UnityEngine.Events;

[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public UnityEvent<int> ScoreChanged = new();

    [SerializeField] TMP_Text scoreDisplay;
    int score = 0;

    public void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        Instance = this;
        ScoreChanged.AddListener(OnScoreChanged);
    }

    public void OnEnemyKilled(BaseEnemy enemy)
    {
        ScoreChanged.Invoke(enemy.ScoreWorth);
    }

    void OnScoreChanged(int scoreDelta)
    {
        score += scoreDelta;
        scoreDisplay.text = "Score: " + score.ToString();

    }

    private void OnDestroy()
    {
        ScoreChanged.RemoveAllListeners();
    }
}
```

```
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

public class BaseEnemy : MonoBehaviour
{

    [SerializeField] SpriteRenderer sprite;
    [SerializeField] Collider2D hurtbox;
    [SerializeField] Rigidbody2D rigidBody;

    [SerializeField] Color normalColor;
    [SerializeField] Color deathColor = Color.red;

    [SerializeField] float deathDuration = 0.0f;

    [SerializeField] int health = 1;

    [SerializeField] float speed = 2.0f;

    [SerializeField] int scoreWorth = 100;

    public int ScoreWorth { get => scoreWorth; }

    public UnityEvent<BaseEnemy> enemyKilled = new();

    bool isAlive = false;

    int currentHealth;
    public virtual void Initialize()
    {
        normalColor = sprite.color;
        Deactivate();
    }
    public virtual void Deactivate()
    {
        hurtbox.enabled = false;
        sprite.enabled = false;
        rigidBody.simulated = false;
    }

    public virtual void Activate()
    {
        hurtbox.enabled = true;
        sprite.enabled = true;
        rigidBody.simulated = true;
        rigidBody.linearVelocity = new Vector2(0, -speed);
        sprite.color = normalColor;
        isAlive = true;
        currentHealth = health;

    }

    public void OnDamageTaken(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Die();
        }
        Debug.Log("Current health is " + currentHealth);
     }

    public virtual async void Die()
    {
        if (!isAlive) return;
        isAlive = false;
        rigidBody.simulated = false;
        await sprite.DOColor(deathColor, deathDuration).AsyncWaitForCompletion();
        enemyKilled.Invoke(this);
        Deactivate();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out BaseProjectile projectile))
        {
            projectile.Deactivate();
            OnDamageTaken(projectile.Damage);
        }
        else if (collision.TryGetComponent(out EnemyGoal goal))
        {
            GameManager.Instance.OnGameOver();
        }
    }
}

```

Enemies subscribe to this function when they are created by the factory. The score manager is capable of extracting a value scoreWorth from the enemy when the enemy is killed, allowing for enemies of any type to increase the score regardless of what type of it is, since the value is stored in the base enemy class.


Using the observer method allows for better performance and more coherent architecture then constant polling. The score manager does not need to know anything about the enemies , and the enemies don't need to know whether or not the score manager exists. This provides more scalability as since there's no hard dependency, any entity that extends from the base enemy class will be able to utilize the score system immediately. As well, since its only performing the function when the event is triggered, its more performant, allowing me to evade some of the potential performance that would come if the score manager had called update every function.

The DLL used was DOTween:
https://assetstore.unity.com/packages/tools/animation/dotween-hotween-v2-27676#description

I used DoTween to interpolate the enemies color after being hit, helping to provide more visual appeal by having the transition be gradual rather then sudden.
