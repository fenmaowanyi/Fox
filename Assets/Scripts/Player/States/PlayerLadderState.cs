using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLadderState : PlayerState
{
    private LadderTrigger ladderTrigger;
    private FootStomp footStomp;
    private float climbSpeed = 3f;
    private float horizontalInput;

    public PlayerLadderState(PlayerController player) : base(player)
    {
        ladderTrigger = player.GetComponentInChildren<LadderTrigger>();
        footStomp = player.GetComponentInChildren<FootStomp>();
    }

    public override void Enter()
    {
        player.animator.SetBool("isClimbing", true);
        player.rb.gravityScale = 0f;
        player.rb.velocity = Vector2.zero;

        player.IgnoreLadderTopCollision(true);
    }

    public override void Update()
    {
        if (ladderTrigger == null || !ladderTrigger.isInLadder)
        {
            if (player.IsGrounded())
                player.TransitionToState(player.IdleState);
            else
                player.TransitionToState(player.FallState);
            return;
        }

        if (Input.GetButtonDown("Jump"))
        {
            player.TransitionToState(player.JumpState);
            return;
        }

        if (Input.GetAxis("Vertical") < -0.1f && player.IsGrounded() && !footStomp.isOnLadder)
        {
            player.TransitionToState(player.IdleState);
            return;
        }

        horizontalInput = Input.GetAxis("Horizontal");
    }

    public override void FixedUpdate()
    {
        float vertical = Input.GetAxis("Vertical");
        player.rb.velocity = new Vector2(horizontalInput * player.moveSpeed, vertical * climbSpeed);

        player.Flip(horizontalInput);

        player.animator.SetFloat("ClimbSpeed", Mathf.Abs(vertical));
    }

    public override void Exit()
    {
        player.animator.SetBool("isClimbing", false);
        player.animator.SetFloat("ClimbSpeed", 0f);
        player.rb.gravityScale = 4f;

        player.IgnoreLadderTopCollision(false);
    }
}
