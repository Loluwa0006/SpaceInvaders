using System;
using UnityEngine;

public class BaseEntity : MonoBehaviour
{

    public Action<BaseEntity> entityDestroyed;

    public virtual void Initialize()
    {

    }

    private void Update()
    {
        Process();
    }

    private void FixedUpdate()
    {
        PhysicsProcess();
    }

    public virtual void Process()
    {

    }

    public virtual void PhysicsProcess()
    {

    }

    private void OnDestroy()
    {
        entityDestroyed?.Invoke(this);
    }


}
