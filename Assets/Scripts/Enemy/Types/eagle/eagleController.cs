using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class eagleController : EnemyController
{
    public enum PatrolType { Horizontal, Vertical }
    public PatrolType patrolType = PatrolType.Horizontal;
    public float patrolDistance = 3f;
    public float patrolSpeed = 1.5f;

    public float chaseRange = 8f;
    public float chaseSpeed = 3f;

    public float attackRange = 4f;
    public float diveSpeed = 6f;
    public float diveCooldown = 2f;

    public float maxChaseDistance = 12f;

    [HideInInspector] public Vector2 patrolStartPos;
    [HideInInspector] public Vector2 diveTarget;
    [HideInInspector] public bool diveHit;
    [HideInInspector] public Vector2 initialSpawnPos;

    public float stateChangeCooldown = 0.2f;
    private float lastStateChangeTime = -1f;
    private bool wasPlayerInChaseRange = false;

    public eagleFlyPatrolState FlyPatrolState { get; private set; }
    public eagleChaseState ChaseState { get; private set; }
    public eagleDiveAttackState DiveAttackState { get; private set; }
    public eagleReturnToStartState ReturnToStartState { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        rb.gravityScale = 0f;
        patrolStartPos = transform.position;
        initialSpawnPos = transform.position;

        faceRight = transform.localScale.x > 0;
    }

    public override void Flip()
    {
        faceRight = !faceRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    public void FlipByVelocity(float horizontalVelocity)
    {
        if (horizontalVelocity > 0.1f && transform.localScale.x < 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x);
            transform.localScale = scale;
            faceRight = true;
        }
        else if (horizontalVelocity < -0.1f && transform.localScale.x > 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = -Mathf.Abs(scale.x);
            transform.localScale = scale;
            faceRight = false;
        }
    }

    protected override void RegisterStates()
    {
        base.RegisterStates();

        FlyPatrolState = new eagleFlyPatrolState(this);
        ChaseState = new eagleChaseState(this);
        DiveAttackState = new eagleDiveAttackState(this);
        ReturnToStartState = new eagleReturnToStartState(this);

        AddState("FlyPatrol", FlyPatrolState);
        AddState("Chase", ChaseState);
        AddState("DiveAttack", DiveAttackState);
        AddState("ReturnToStart", ReturnToStartState); 
    }

    protected override string GetInitialState()
    {
        return "FlyPatrol";
    }

    public override void TransitionToState(string stateName)
    {
        bool isUrgent = stateName == "Hurt" || stateName == "Dead" || stateName == "DiveAttack";
        if (!isUrgent && Time.time - lastStateChangeTime < stateChangeCooldown)
            return;

        if (stateName == "Patrol")
        {
            if (player != null && IsPlayerInChaseRange())
                stateName = "Chase";
            else
                stateName = "FlyPatrol";
        }

        lastStateChangeTime = Time.time;

        base.TransitionToState(stateName);
    }

    public override bool ShouldTurn()
    {
        return false;
    }

    public bool IsPlayerInChaseRange()
    {
        if (player == null) return false;

        float dist = Vector2.Distance(transform.position, player.position);
        float threshold = chaseRange;
        if (CurrentState == ChaseState)
            threshold = chaseRange + 0.5f;
        return dist <= threshold;
    }

    public bool IsPlayerInAttackRange()
    {
        if (player == null) return false;
        return Vector2.Distance(transform.position, player.position) <= attackRange;
    }

    public bool IsOutOfMaxChaseRange()
    {
        if (player == null) return true;

        float dist = Vector2.Distance(transform.position, player.position);
        float threshold = maxChaseDistance;
        if (CurrentState == ChaseState)
            threshold = maxChaseDistance + 1.0f;
        return dist > threshold;
    }

    public bool IsTouchingGround()
    {
        if (col == null) return false;
        RaycastHit2D hit = Physics2D.Raycast(col.bounds.center, Vector2.down, col.bounds.extents.y + 0.1f, groundLayer);
        return hit.collider != null;
    }

    public void MoveTowards(Vector2 target, float speed)
    {
        Vector2 direction = (target - (Vector2)transform.position).normalized;
        rb.velocity = direction * speed;
    }

    public bool ReachedPatrolBoundary()
    {
        if (patrolType == PatrolType.Horizontal)
            return Mathf.Abs(transform.position.x - patrolStartPos.x) >= patrolDistance;
        else
            return Mathf.Abs(transform.position.y - patrolStartPos.y) >= patrolDistance;
    }

    public void ResetPatrolStartPosition()
    {
        patrolStartPos = transform.position;
    }

    protected override void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, maxChaseDistance);
    }
}