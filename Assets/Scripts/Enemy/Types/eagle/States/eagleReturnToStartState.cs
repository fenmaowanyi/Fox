using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class eagleReturnToStartState : EnemyState
{
    private eagleController eagle;
    private Vector2 returnDirection;

    public eagleReturnToStartState(EnemyController enemy) : base(enemy)
    {
        eagle = enemy as eagleController;
    }

    public override void Enter()
    {
        eagle.animator.SetBool("isMoving", true);

        Vector2 toStart = eagle.initialSpawnPos - (Vector2)eagle.transform.position;
        returnDirection = toStart.normalized;

        if (returnDirection.x > 0.1f)
        {
            Vector3 scale = eagle.transform.localScale;
            scale.x = Mathf.Abs(scale.x);
            eagle.transform.localScale = scale;
            eagle.faceRight = true;
        }
        else if (returnDirection.x < -0.1f)
        {
            Vector3 scale = eagle.transform.localScale;
            scale.x = -Mathf.Abs(scale.x);
            eagle.transform.localScale = scale;
            eagle.faceRight = false;
        }
    }

    public override void Update()
    {
        float dist = Vector2.Distance(eagle.transform.position, eagle.initialSpawnPos);
        if (dist <= 0.5f)
        {
            eagle.TransitionToState("FlyPatrol");
            return;
        }
    }

    public override void FixedUpdate()
    {
        eagle.rb.velocity = returnDirection * eagle.patrolSpeed;
    }

    public override void Exit()
    {
        eagle.animator.SetBool("isMoving", false);
    }
}
