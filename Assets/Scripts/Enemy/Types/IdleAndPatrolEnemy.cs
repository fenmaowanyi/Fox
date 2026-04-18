using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdleAndPatrolEnemy : EnemyController
{
    public float chaseRange = 5f;

    public EnemyChaseState ChaseState { get; private set; }
    protected override void RegisterStates()
    {
        base.RegisterStates(); // Hurt 和 Dead

        ChaseState = new EnemyChaseState(this);

        AddState("Idle", new EnemyIdleState(this));
        AddState("Patrol", new EnemyPatrolState(this));
        AddState("Chase", ChaseState);
    }

    protected override string GetInitialState()
    {
        return "Patrol";
    }
}
