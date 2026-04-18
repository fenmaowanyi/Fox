using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator animator;
    private PlayerController controller;
    private Rigidbody2D rb;

    private readonly int SpeedHash = Animator.StringToHash("SpeedX");
    private readonly int IsGroundedHash = Animator.StringToHash("isGrounded");
    private readonly int VerticalSpeedHash = Animator.StringToHash("SpeedY");




    private void Awake()
    {
        animator = GetComponent<Animator>();
        controller = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        UpdateMovementAnimation();
        UpdateJumpAndFallAnimation();
    }

    private void UpdateMovementAnimation()
    {
        float horizontalSpeed = Mathf.Abs(rb.velocity.x);
        animator.SetFloat(SpeedHash, horizontalSpeed);
    }

    private void UpdateJumpAndFallAnimation()
    {
        bool isGrounded = controller.IsGrounded();
        float verticalVelocity = rb.velocity.y;

        animator.SetBool(IsGroundedHash, isGrounded);
        animator.SetFloat(VerticalSpeedHash, verticalVelocity);
    }
}

