using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    //Movement Settings
    public float moveSpeed = 5f;
    public float crouchMoveSpeed = 3f;
    public float crouchHeightScale = 0.5f;
    public float jumpForce = 16f;
    public int maxJumpCount = 1;
    public LayerMask groundLayer;
    public LayerMask enemyLayer;

    [SerializeField] private float groundCheckDistance = 0.1f;
    [HideInInspector] public int remainingJumps;
    [HideInInspector] public float groundResetCooldown;

    [HideInInspector] public Rigidbody2D rb;
    [HideInInspector] public CapsuleCollider2D col;
    [HideInInspector] public Animator animator;
    [HideInInspector] public Vector2 originalColliderSize;
    [HideInInspector] public Vector2 originalColliderOffset;

    //Health Settings
    public int maxHealth = 1;
    [HideInInspector] public int currentHealth;
    [HideInInspector] public Vector2 hurtKnockbackDirection;

    [HideInInspector] public bool justStomped = false;

    //State Machine
    private PlayerState currentState;
    public PlayerState CurrentState => currentState;

    public delegate void HealthChangedHandler(int currentHealth, int maxHealth);
    public event HealthChangedHandler OnHealthChanged;

    public PlayerIdleState IdleState { get; private set; }
    public PlayerRunState RunState { get; private set; }
    public PlayerJumpState JumpState { get; private set; }
    public PlayerFallState FallState { get; private set; }
    public PlayerHurtState HurtState { get; private set; }
    public PlayerDeadState DeadState { get; private set; }
    public PlayerCrouchState CrouchState { get; private set; }
    public PlayerLadderState LadderState { get; private set; }
    public static PlayerController Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<CapsuleCollider2D>();
        animator = GetComponent<Animator>();

        originalColliderSize = col.bounds.size;
        originalColliderOffset = col.offset;

        IdleState = new PlayerIdleState(this);
        RunState = new PlayerRunState(this);
        JumpState = new PlayerJumpState(this);
        FallState = new PlayerFallState(this);
        HurtState = new PlayerHurtState(this);
        DeadState = new PlayerDeadState(this);
        CrouchState = new PlayerCrouchState(this);
        LadderState = new PlayerLadderState(this);
    }

    private void Start()
    {
        remainingJumps = maxJumpCount;
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        TransitionToState(IdleState);
    }

    private void Update()
    {
        UpdateGroundCooldown();
        currentState?.Update();
    }

    private void FixedUpdate()
    {
        currentState?.FixedUpdate();
    }

    private void UpdateGroundCooldown()
    {
        if (groundResetCooldown > 0f)
            groundResetCooldown -= Time.deltaTime;

        if (IsGrounded() && groundResetCooldown <= 0f && remainingJumps != maxJumpCount)
            remainingJumps = maxJumpCount;
    }

    public void TransitionToState(PlayerState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState?.Enter();
    }

    public bool IsGrounded()
    {
        Vector2 origin = new Vector2(col.bounds.center.x, col.bounds.min.y);
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, groundCheckDistance, groundLayer);
        return hit.collider != null;
    }

    public void ApplyHorizontalMovement(float input)
    {
        rb.velocity = new Vector2(input * moveSpeed,rb.velocity.y);
    }

    public void SetCrouchCollider(bool crouching)
    {
        if (crouching)
        {
            float newHeight = originalColliderSize.y * crouchHeightScale;
            float heightDifference = originalColliderSize.y - newHeight;
            col.GetComponent<CapsuleCollider2D>().size = new Vector2(originalColliderSize.x, newHeight);
            col.GetComponent<CapsuleCollider2D>().offset = new Vector2(originalColliderOffset.x, originalColliderOffset.y - heightDifference / 3f);
        }
        else
        {
            col.GetComponent<CapsuleCollider2D>().size = originalColliderSize;
            col.GetComponent<CapsuleCollider2D>().offset = originalColliderOffset;
        }
    }

    public void ApplyHorizontalCrouchMovement(float input)
    {
        rb.velocity = new Vector2(input * crouchMoveSpeed,rb.velocity.y);
    }

    public bool ShouldEnterLadder()
    {
        var ladderTrigger = GetComponentInChildren<LadderTrigger>();
        var footStomp = GetComponentInChildren<FootStomp>();
        return ladderTrigger != null && ladderTrigger.isInLadder && Input.GetAxis("Vertical") > 0.1f || footStomp !=null && footStomp.isOnLadder && !ladderTrigger.isInLadder && Input.GetAxis("Vertical") < -0.1f;
    }

    public void Flip(float direction)
    {
        if (direction != 0)
        {
            if (direction == 0) return;
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * (direction > 0 ? 1 : -1);
            transform.localScale = scale;
        }
    }

    public void PerfomJump()
    {
        rb.velocity = new Vector2(rb.velocity.x,0f);
        rb.velocity += Vector2.up * jumpForce;
        remainingJumps--;
        groundResetCooldown = 0.05f;

        AudioManager.Instance?.PlaySFX(AudioManager.Instance.jumpClip);
    }

    public void TryJump()
    {
        if (remainingJumps > 0)
        {
            PerfomJump();
            TransitionToState(JumpState);
        }
    }

    public void ForceJump()
    {
        PerfomJump();
        TransitionToState(JumpState);
    }

    public void StompEnemy(GameObject enemy)
    {
        if (rb.velocity.y > 0f) return;

        ForceJump();
        AudioManager.Instance?.PlaySFX(AudioManager.Instance.stompClip);

        justStomped = true;
        StartCoroutine(ResetStompFlag());
    }

    private IEnumerator ResetStompFlag()
    {
        yield return new WaitForSeconds(0.2f);
        justStomped = false;
    }

    public void TakeDamage(int damage,Vector2 damageSourcePosition)
    {
        if (currentState == DeadState) return;
        if (currentState == HurtState) return;

        currentHealth -= damage;
        
        if(currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
        else
        {
            hurtKnockbackDirection = (Vector2)transform.position - damageSourcePosition;
            hurtKnockbackDirection.y = 0f;
            hurtKnockbackDirection.Normalize();

            TransitionToState(HurtState);
        }

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(int damage)//兼容无来源伤害(陷阱等)
    {
        TakeDamage(damage, transform.position);
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void Die()
    {
        if (currentState == DeadState)
            return;
        TransitionToState(DeadState);
    }

    public void IgnoreLadderTopCollision(bool ignore)
    {
        Physics2D.IgnoreLayerCollision(
            LayerMask.NameToLayer("Player"),
            LayerMask.NameToLayer("LadderTop"),
            ignore
        );
    }

    public void ResetToAliveState()
    {
        // 恢复生命值
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        // 恢复碰撞体
        col.enabled = true;
        rb.simulated = true;
        SetCrouchCollider(false); // 确保站立碰撞体
        GetComponentInChildren<BoxCollider2D>().enabled = true;

        // 重置跳跃次数
        remainingJumps = maxJumpCount;

        if (IsGrounded())
            TransitionToState(IdleState);
        else
            TransitionToState(FallState);

        // 通知摄像机重新跟随（如果之前解除了）
        var cinemachineCam = Object.FindObjectOfType<Cinemachine.CinemachineVirtualCamera>();
        if (cinemachineCam != null)
            cinemachineCam.Follow = transform;
    }

}