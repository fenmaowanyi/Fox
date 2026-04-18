using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyChaseState : EnemyState
{
    private float chaseSpeedMultiplier = 1.5f;
    private float chaseDurationAfterLost = 0.5f; 
    private float lostTimer;
    private bool playerLost;

    public EnemyChaseState(EnemyController enemy) : base(enemy) { }

    public override void Enter()
    {
        lostTimer = 0f;
        playerLost = false;
        enemy.animator.SetBool("isMoving", true);
    }

    public override void Update()
    {
        IdleAndPatrolEnemy basic = enemy as IdleAndPatrolEnemy;

        if (basic == null) return;

        bool inRange = enemy.player != null && Vector2.Distance(enemy.transform.position, enemy.player.position) <= basic.chaseRange;

        if (inRange)
        {
            playerLost = false;
            lostTimer = 0f;
        }
        else
        {
            playerLost = true;
            lostTimer += Time.deltaTime;
        }

        if (playerLost && lostTimer >= chaseDurationAfterLost)
        {
            enemy.TransitionToState("Patrol");
        }
    }

    public override void FixedUpdate()
    {
        if (enemy.player == null) return;

        Vector2 direction = (enemy.player.position - enemy.transform.position).normalized;
        float chaseSpeed = enemy.moveSpeed * chaseSpeedMultiplier;
        enemy.rb.velocity = new Vector2(direction.x * chaseSpeed, enemy.rb.velocity.y);

        if (direction.x > 0.1f)
        {
            Vector3 scale = enemy.transform.localScale;
            scale.x = Mathf.Abs(scale.x);
            enemy.transform.localScale = scale;
            enemy.faceRight = true;
        }
        else if (direction.x < -0.1f)
        {
            Vector3 scale = enemy.transform.localScale;
            scale.x = -Mathf.Abs(scale.x);
            enemy.transform.localScale = scale;
            enemy.faceRight = false;
        }
    }

    public override void Exit()
    {
        enemy.animator.SetBool("isMoving", false);
        enemy.Move(0f);
    }

}