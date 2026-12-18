using UnityEngine;

public class BaseProjectile : MonoBehaviour
{
    [SerializeField] Rigidbody2D rigidBody;
    [SerializeField] SpriteRenderer spriteRenderer;

    [SerializeField] int damage = 1;
    [SerializeField] float speed = 5.0f;
    bool initialized = false;

    public int Damage { get => damage; }
    
    public void Initialize()
    {
        if (initialized) return;
        initialized = true;
        Deactivate();
    }



    public void Deactivate() 
    {
        rigidBody.simulated = false;
        spriteRenderer.enabled = false;
    }

    public void Activate()
    {
        rigidBody.simulated = true;
        rigidBody.linearVelocity = new Vector2(0, speed);
        spriteRenderer.enabled = true;
    }
}
