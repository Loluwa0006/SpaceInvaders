using UnityEngine;

public class PlayerCombatState : BaseState
{
    [SerializeField] PlayerEntity playerEntity;
    [SerializeField] float movementSpeed = 5f;
    float movementInput = 0;

    bool movementChanged = false;
    public override void Process()
    {
        float newMovementInput = Input.GetAxisRaw("Horizontal");
        movementChanged = newMovementInput != movementInput;
        if (movementChanged)
        {
            movementInput = newMovementInput;
        }
    }

    public override void PhysicsProcess()
    {
        if (movementChanged)
        {
            //lateral movement only
            playerEntity.rigidBody.linearVelocity = new Vector2(movementInput * movementSpeed, 0);
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            GameFactory.Instance.GetNewBullet(playerEntity.transform.position);
        }
    }
}
