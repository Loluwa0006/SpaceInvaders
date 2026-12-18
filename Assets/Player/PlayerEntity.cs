using UnityEngine;

public class PlayerEntity : BaseEntity
{
    public Rigidbody2D rigidBody;

    [SerializeField] EntityStateMachine stateMachine;

    private void Awake()
    {
        stateMachine.Initialize();
    }

    private void Update()
    {
        stateMachine.Process();
    }

    private void FixedUpdate()
    {
        stateMachine.PhysicsProcess();
    }
}
