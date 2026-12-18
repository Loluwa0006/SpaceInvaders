using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDeathState : BaseState
{
    [SerializeField] PlayerEntity playerEntity;
    [SerializeField] float movementSpeed = 2.0f;

    [SerializeField] SpriteRenderer playerSprite;
    [SerializeField] Color DestructionColor = Color.red;

    float movementInput = 0;

    bool movementChanged = false;

    float cooldownTracker = 0.0f;



    public override void Enter(Dictionary<string, object> message = null)
    {
        base.Enter(message);
        playerSprite.DOColor(DestructionColor, 0.2f);

    }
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
}
}
