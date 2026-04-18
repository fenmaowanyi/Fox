using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class eagleChaseState : EnemyState
{
    private eagleController eagle;

    public eagleChaseState(EnemyController enemy) : base(enemy)
    {
        eagle = enemy as eagleController;
    }

    public override void Enter()
    {
        eagle.animator.SetBool("isMoving", true);
    }

    public override void Update()
    {
        if (eagle.player == null || eagle.IsOutOfMaxChaseRange())
        {
            eagle.TransitionToState("ReturnToStart");
            return;
        }

        if (eagle.IsPlayerInAttackRange())
        {
            Vector2 toPlayer = (eagle.player.position - eagle.transform.position).normalized;
            if (toPlayer.y < 0f)
                eagle.TransitionToState("DiveAttack");
        }
    }

    public override void FixedUpdate()
    {
        if (eagle.player != null)
        {
            Vector2 dir = (eagle.player.position - eagle.transform.position).normalized;
            eagle.rb.velocity = dir * eagle.chaseSpeed;

            if (dir.x > 0.1f)
            {
                Vector3 scale = eagle.transform.localScale;
                scale.x = Mathf.Abs(scale.x);
                eagle.transform.localScale = scale;
                eagle.faceRight = true;
            }
            else if (dir.x < -0.1f)
            {
                Vector3 scale = eagle.transform.localScale;
                scale.x = -Mathf.Abs(scale.x);
                eagle.transform.localScale = scale;
                eagle.faceRight = false;
            }
        }
    }

    public override void Exit()
    {
        eagle.animator.SetBool("isMoving", false);
    }
}
