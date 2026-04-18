using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPatrolState : EnemyState
{
    private float patrolDuration = 4f;
    private float timer;

    public EnemyPatrolState(EnemyController enemy) : base(enemy) { }
    public override void Enter()
    {
        timer = patrolDuration;
        enemy.animator.SetBool("isMoving", true);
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

        if (enemy.ShouldTurn())
        {
            enemy.Flip();
        }

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            enemy.TransitionToState("Idle");
        }
    }

    public override void FixedUpdate()
    {
        float direction = enemy.faceRight ? 1f : -1f;
        enemy.Move(direction);
    }

    public override void Exit()
    {
        enemy.animator.SetBool("isMoving", false);
    }
}
