using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJumpState : PlayerState
{
    public PlayerJumpState(PlayerController player) : base(player) { }

    public override void Enter()
    {
        player.animator.SetTrigger("Jump");
    }

    public override void Update()
    {
        if (player.rb.velocity.y < 0.1f)
            player.TransitionToState(player.FallState);

        if (player.ShouldEnterLadder())
        {
            player.TransitionToState(player.LadderState);
            return;
        }

        if (Input.GetButtonDown("Jump"))
            player.TryJump();
    }

    public override void FixedUpdate()
    {
        float horizontal = Input.GetAxis("Horizontal");
        player.ApplyHorizontalMovement(horizontal);
        player.Flip(horizontal);
    }

    public override void Exit()
    {
        player.animator.ResetTrigger("Jump");
    }
}
