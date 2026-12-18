using UnityEngine;

public class BaseProjectile : MonoBehaviour
{
    [SerializeField] Rigidbody2D rigidBody;
    bool initialized = false;
    public void Initialize(float speed)
    {
        if (initialized) return;
        rigidBody.linearVelocity = new Vector2(0, speed);
        initialized = true;
    }

    public void Deactivate() 
    {
        
    }
}
