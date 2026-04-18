using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDeadState : EnemyState
{
    public EnemyDeadState(EnemyController enemy) : base(enemy) { }

    public override void Enter()
    {
        enemy.animator.SetTrigger("Die");
        enemy.Move(0f);
        enemy.DisableCollider();
        enemy.rb.velocity = Vector2.zero;
        enemy.rb.simulated = false;

        enemy.StartCoroutine(DestroyAfterDelay());
    }

    private System.Collections.IEnumerator DestroyAfterDelay()
    {
        yield return new WaitForSeconds(0.5f);
        enemy.DestroyEnemy();
    }

    public override void Exit()
    {
        enemy.animator.ResetTrigger("Die");
    }
}
