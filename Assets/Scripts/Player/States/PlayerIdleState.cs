using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerIdleState : PlayerState
{
    public PlayerIdleState(PlayerController player) : base(player) { }

    public override void Enter()
    {

    }

    public override void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        bool crouch = Input.GetButton("Crouch");

        if (player.IsGrounded())
        {
            if (Mathf.Abs(horizontal) > 0.1f && !crouch)
                player.TransitionToState(player.RunState);

            if (crouch)
                player.TransitionToState(player.CrouchState);
        }
        if (player.ShouldEnterLadder())
        {
            player.TransitionToState(player.LadderState);
            return;
        }
        else
        {
            player.TransitionToState(player.rb.velocity.y > 0.1f ? player.JumpState : player.FallState);
        }

        if (Input.GetButtonDown("Jump"))
            player.TryJump();

    }

    public override void FixedUpdate()
    {
        player.ApplyHorizontalMovement(0f);
        player.Flip(0f);
    }
}
