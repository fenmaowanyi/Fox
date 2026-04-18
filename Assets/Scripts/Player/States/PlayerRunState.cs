using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerRunState : PlayerState
{
    public PlayerRunState(PlayerController player) : base(player) { }

    public override void Enter()
    {

    }

    public override void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        if (!player.IsGrounded())
        {
            player.TransitionToState(player.rb.velocity.y > 0.1f ? player.JumpState : player.FallState);
            return;
        }

        if (Mathf.Abs(horizontal) < 0.1f)
        {
            player.TransitionToState(player.IdleState);
            return;
        }

        if (player.ShouldEnterLadder())
        {
            player.TransitionToState(player.LadderState);
            return;
        }

        if (Input.GetButtonDown("Jump"))
            player.TryJump();

        if (Input.GetButton("Crouch"))
            player.TransitionToState(player.CrouchState);
    }

    public override void FixedUpdate()
    {
        float horizontal = Input.GetAxis("Horizontal");
        player.ApplyHorizontalMovement(horizontal);
        player.Flip(horizontal);
    }
}
