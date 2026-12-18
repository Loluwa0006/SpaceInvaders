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
