    using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class eagleDiveAttackState : EnemyState
{
    private eagleController eagle;
    private float stateTimer;
    private Vector2 diveDirection;

    public eagleDiveAttackState(EnemyController enemy) : base(enemy)
    {
        eagle = enemy as eagleController;
    }

    public override void Enter()
    {
        stateTimer = 0f;
        eagle.diveHit = false;

        if (eagle.player != null)
            diveDirection = (eagle.player.position - eagle.transform.position).normalized;
        else
            diveDirection = Vector2.down;

        if (diveDirection.x > 0.1f)
        {
            Vector3 scale = eagle.transform.localScale;
            scale.x = Mathf.Abs(scale.x);
            eagle.transform.localScale = scale;
            eagle.faceRight = true;
        }
        else if (diveDirection.x < -0.1f)
        {
            Vector3 scale = eagle.transform.localScale;
            scale.x = -Mathf.Abs(scale.x);
            eagle.transform.localScale = scale;
            eagle.faceRight = false;
        }

        eagle.animator.SetTrigger("Dive");
    }

    public override void Update()
    {
        stateTimer += Time.deltaTime;

        if (eagle.IsTouchingGround() || eagle.diveHit || stateTimer > 3f)
        {
            eagle.TransitionToState("ReturnToStart");
            return;
        }
    }

    public override void FixedUpdate()
    {
        eagle.rb.velocity = diveDirection * eagle.diveSpeed;
    }

    public override void Exit()
    {
        eagle.animator.ResetTrigger("Dive");
        eagle.diveHit = false;
    }

    public void OnHitPlayer()
    {
        eagle.diveHit = true;
    }
}
