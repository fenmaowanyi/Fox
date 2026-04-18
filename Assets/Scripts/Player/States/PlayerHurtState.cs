using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHurtState : PlayerState
{
    private float hurtDuration = 0.5f;
    private float invincibleDuration = 1.5f;
    private float timer;
    private bool isInvincible;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Coroutine flashCoroutine;

    public PlayerHurtState(PlayerController player) : base(player) { }

    public override void Enter()
    {
        timer = hurtDuration;
        isInvincible = true;

        player.animator.SetTrigger("Hurt");

        //受伤闪烁
        spriteRenderer = player.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
            flashCoroutine = player.StartCoroutine(FlashRoutine());
        }

        float knockbackForce = 5f;
        Vector2 knockback = player.hurtKnockbackDirection * knockbackForce;
        knockback.y = 3f;
        player.rb.velocity = knockback;
            
        player.StartCoroutine(DisableInvincibilityAfterDelay());
    }

    private System.Collections.IEnumerator FlashRoutine()
    {
        float flashInterval = 0.1f;
        Color transparent = new Color(originalColor.r, originalColor.g, originalColor.b, 0.5f);
        float elapsed = 0f;

        while (elapsed < invincibleDuration)
        {
            spriteRenderer.color = transparent;
            yield return new WaitForSeconds(flashInterval);
            spriteRenderer.color = originalColor;
            yield return new WaitForSeconds(flashInterval);
            elapsed += flashInterval * 2;
        }
        spriteRenderer.color = originalColor;
    }

    private System.Collections.IEnumerator DisableInvincibilityAfterDelay()
    {
        yield return new WaitForSeconds(invincibleDuration);
        isInvincible = false;
    }

    public override void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            if (player.IsGrounded())
                player.TransitionToState(player.IdleState);
            else
                player.TransitionToState(player.FallState);
        }
    }

    public override void FixedUpdate()
    {

    }

    public override void Exit()
    {
        isInvincible = false;

        if (flashCoroutine != null)
        {
            player.StopCoroutine(flashCoroutine);
            flashCoroutine = null;
        }
        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;

        player.animator.ResetTrigger("Hurt");
    }

    public bool IsInvincible() => isInvincible;
}