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
