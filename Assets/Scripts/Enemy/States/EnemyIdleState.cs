using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyIdleState : EnemyState
{
    private float idleDuration = 2f;
    private float timer;

    public EnemyIdleState(EnemyController enemy) : base(enemy) { }

    public override void Enter()
    {
        timer = idleDuration;
        enemy.animator.SetBool("isMoving", false);
        enemy.Move(0f);
    }

    public override void Update()
    {
        if (enemy is IdleAndPatrolEnemy basic && basic.ChaseState != null)
        {
            if (enemy.player != null && Vector2.Distance(enemy.transform.position, enemy.player.position) <= basic.chaseRange)
            {
                enemy.TransitionToState("Chase");
                return;
            }
        }

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            enemy.TransitionToState("Patrol");
        }
    }
}
