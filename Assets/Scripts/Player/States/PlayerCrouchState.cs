using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCrouchState : PlayerState
{
    public PlayerCrouchState(PlayerController player) : base(player) { }

    public Collider2D col;

    public override void Enter()
    {
        player.animator.SetBool("Crouch",true);
        col = player.GetComponent<CapsuleCollider2D>();
        player.SetCrouchCollider(true);
    }

    public override void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        bool crouch = Input.GetButton("Crouch");

        if (!player.IsGrounded())
        {
            player.TransitionToState(player.rb.velocity.y > 0.1f ? player.JumpState : player.FallState);
            return;
        }

        if (player.IsGrounded()&&!crouch)
        {
            if (CanStandUp())
            {
                if (Mathf.Abs(horizontal) > 0.1f)
                    player.TransitionToState(player.RunState);
                else
                    player.TransitionToState(player.IdleState);
                return;
            }
        }
    }

    public override void FixedUpdate()
    {
        float horizontal = Input.GetAxis("Horizontal");
        player.ApplyHorizontalCrouchMovement(horizontal);
        player.Flip(horizontal);
    }

    public override void Exit()
    {
        player.animator.SetBool("Crouch", false);
        player.SetCrouchCollider(false);
    }

    private bool CanStandUp()
    {
        float checkDistance = player.originalColliderSize.y * 0.5f;
        Vector2 origin = player.col.bounds.center;
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.up, checkDistance, player.groundLayer);
        return hit.collider == null;
    }
}
