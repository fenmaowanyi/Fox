using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicPatrolEnemy : EnemyController
{
    protected override void RegisterStates()
    {
        base.RegisterStates(); // Hurt 和 Dead
        AddState("Patrol", new EnemyPatrolState(this));
    }

    protected override string GetInitialState()
    {
        return "Patrol";
    }
}
