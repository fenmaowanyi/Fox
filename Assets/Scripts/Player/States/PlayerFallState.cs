using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFallState : PlayerState
{
    public PlayerFallState(PlayerController player) : base(player) { }

    public override void Enter()
    {

    }

    public override void Update()
    {
        if (player.IsGrounded())
        {
            float horizontal = Input.GetAxis("Horizontal");
            player.TransitionToState(Mathf.Abs(horizontal) > 0.1f ? player.RunState : player.IdleState);
            return;
        }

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
}