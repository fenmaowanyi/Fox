using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class eagleFlyPatrolState : EnemyState
{
    private eagleController eagle;
    private Vector2 moveDirection;
    private float flipCooldown;

    public eagleFlyPatrolState(EnemyController enemy) : base(enemy)
    {
        eagle = enemy as eagleController;
    }

    public override void Enter()
    {
        flipCooldown = 0f;

        DecideMoveDirection();

        eagle.animator.SetBool("isMoving", true);
    }

    private void DecideMoveDirection()
    {
        float distToSpawn = Vector2.Distance(eagle.transform.position, eagle.initialSpawnPos);

        if (distToSpawn > eagle.patrolDistance)
        {
            Vector2 dir = (eagle.initialSpawnPos - (Vector2)eagle.transform.position).normalized;
            SetDirectionByVector(dir);
        }
        else
        {
            if (eagle.patrolType == eagleController.PatrolType.Horizontal)
                moveDirection = eagle.faceRight ? Vector2.right : Vector2.left;
            else
                moveDirection = eagle.faceRight ? Vector2.up : Vector2.down;
        }
    }

    private void SetDirectionByVector(Vector2 dir)
    {
        if (eagle.patrolType == eagleController.PatrolType.Horizontal)
        {
            eagle.faceRight = dir.x > 0;
            moveDirection = eagle.faceRight ? Vector2.right : Vector2.left;
        }
        else
        {
            eagle.faceRight = dir.y > 0;
            moveDirection = eagle.faceRight ? Vector2.up : Vector2.down;
        }

        Vector3 scale = eagle.transform.localScale;
        scale.x = eagle.faceRight ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
        eagle.transform.localScale = scale;
    }

    public override void Update()
    {
        if (flipCooldown > 0f)
            flipCooldown -= Time.deltaTime;

        if (eagle.IsPlayerInChaseRange())
        {
            eagle.TransitionToState("Chase");
            return;
        }

        if (flipCooldown <= 0f && eagle.ReachedPatrolBoundary())
        {
            eagle.Flip();
            flipCooldown = 0.2f;

            if (eagle.patrolType == eagleController.PatrolType.Horizontal)
                moveDirection = eagle.faceRight ? Vector2.right : Vector2.left;
            else
                moveDirection = eagle.faceRight ? Vector2.up : Vector2.down;
        }
    }

    public override void FixedUpdate()
    {
        eagle.rb.velocity = moveDirection * eagle.patrolSpeed;
    }

    public override void Exit()
    {
        eagle.animator.SetBool("isMoving", false);
    }
}
