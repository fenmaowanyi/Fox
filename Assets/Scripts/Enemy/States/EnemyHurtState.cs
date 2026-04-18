using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHurtState : EnemyState
{
    private float timer;

    public EnemyHurtState(EnemyController enemy) : base(enemy) { }

    public override void Enter()
    {
        timer = enemy.hurtInvincibleTime;
        enemy.isInvincible = true;
        enemy.animator.SetTrigger("Hurt");

        enemy.Move(0f);

        //击退
        Vector2 knockback = enemy.hurtKnockbackDirection * enemy.knockbackForce;
        knockback.y = 2f;
        enemy.rb.velocity = knockback;

        enemy.StartCoroutine(InvincibilityCoroutine());
    }

    private System.Collections.IEnumerator InvincibilityCoroutine()
    {
        float flashInterval = 0.1f;
        Color original = enemy.spriteRenderer.color;
        Color flash = new Color(original.r, original.g, original.b, 0.5f);
        float elapsed = 0f;

        while (elapsed < enemy.hurtInvincibleTime)
        {
            enemy.spriteRenderer.color = flash;
            yield return new WaitForSeconds(flashInterval);
            enemy.spriteRenderer.color = original;
            yield return new WaitForSeconds(flashInterval);
            elapsed += flashInterval * 2;
        }
        enemy.spriteRenderer.color = original;
    }

    public override void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            enemy.isInvincible = false;
            if (enemy.currentHealth > 0)
                enemy.TransitionToState("Patrol");
        }
    }

    public override void Exit()
    {
        enemy.isInvincible = false;
        enemy.animator.ResetTrigger("Hurt");
    }
}
