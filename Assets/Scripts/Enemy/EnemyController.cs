using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    //Movement Settings
    public float moveSpeed = 2f;
    public bool faceRight = true;

    //Patrol Settings
    public Transform groundCheckPoint;
    public Transform wallCheckPoint;
    public float groundCheckDistance = 0.5f;
    public float wallCheckDistance = 0.5f;
    public LayerMask groundLayer;

    //Health Settings
    public int maxHealth = 1;
    [HideInInspector] public int currentHealth;

    //Combat Settings
    public float knockbackForce = 5f;
    public float hurtInvincibleTime = 1f;
    [HideInInspector] public bool isInvincible;

    [HideInInspector] public Rigidbody2D rb;
    [HideInInspector] public Collider2D col;
    [HideInInspector] public Animator animator;
    [HideInInspector] public SpriteRenderer spriteRenderer;

    public bool dropOnDeath = true;
    public string[] dropPoolTags;
    [Range(0f, 1f)] public float dropChance = 0.5f;

    private EnemyState currentState;
    public EnemyState CurrentState => currentState;

    protected Dictionary<string, EnemyState> states = new Dictionary<string, EnemyState>();

    [HideInInspector] public Vector2 hurtKnockbackDirection;

    [HideInInspector] public Transform player;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        RegisterStates();
    }

    protected virtual void Start()
    {
        player = PlayerController.Instance?.transform;

        currentHealth = maxHealth;
        TransitionToState(GetInitialState());
    }

    protected virtual void Update()
    {
        currentState?.Update();
    }

    protected virtual void FixedUpdate()
    {
        currentState?.FixedUpdate();
    }

    protected virtual void RegisterStates()
    {
        AddState("Hurt", new EnemyHurtState(this));
        AddState("Dead", new EnemyDeadState(this));
    }

    protected virtual string GetInitialState()
    {
        return "Patrol";
    }

    protected void AddState(string name, EnemyState state)
    {
        states[name] = state;
    }

    public virtual void TransitionToState(string stateName)
    {
        if (!states.ContainsKey(stateName))
        {
            Debug.LogError($"State '{stateName}' not registered on {gameObject.name}!");
            return;
        }
        currentState?.Exit();
        currentState = states[stateName];
        currentState?.Enter();
    }

    public void TransitionToState(EnemyState state)
    {
        currentState?.Exit();
        currentState = state;
        currentState?.Enter();
    }

    public virtual void Move(float direction)
    {
        rb.velocity = new Vector2(direction * moveSpeed, rb.velocity.y);
    }

    public virtual void Flip()
    {
        faceRight = !faceRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    public virtual bool ShouldTurn()
    {
        if (groundCheckPoint == null) return false;

        RaycastHit2D groundHit = Physics2D.Raycast(groundCheckPoint.position, Vector2.down, groundCheckDistance, groundLayer);
        bool noGround = groundHit.collider == null;

        Vector2 direction = faceRight ? Vector2.right : Vector2.left;
        RaycastHit2D wallHit = Physics2D.Raycast(wallCheckPoint.position, direction, wallCheckDistance, groundLayer);
        bool hasWall = wallHit.collider != null;

        return noGround || hasWall;
    }

    public virtual void TakeDamage(int damage, Vector2 damageSourcePosition)
    {
        if (currentHealth <= 0) return;
        if (currentState is EnemyDeadState) return;
        if (isInvincible) return;

        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
        else
        {
            hurtKnockbackDirection = (Vector2)transform.position - damageSourcePosition;
            hurtKnockbackDirection.y = 0;
            hurtKnockbackDirection.Normalize();
            TransitionToState("Hurt");
        }
    }

    public virtual void Die()
    {
        if (currentHealth > 0) currentHealth = 0;
        if (currentState is EnemyDeadState) return;

            Debug.Log($"{gameObject.name} died, dropping items...");
        if (dropOnDeath)
        {
            DropItems();
        }

        TransitionToState("Dead");
    }

    protected virtual void DropItems()
    {
        if (dropPoolTags == null || dropPoolTags.Length == 0) return;
        if (dropChance <= 0f) return;

        var validTags = new System.Collections.Generic.List<string>();
        foreach (var tag in dropPoolTags)
        {
            if (!string.IsNullOrEmpty(tag) && tag != "Untagged")
                validTags.Add(tag);
        }

        if (validTags.Count == 0)
        {
            Debug.LogWarning($"{gameObject.name}: No valid drop tags configured.");
            return;
        }

        string selectedTag = validTags[Random.Range(0, validTags.Count)];

        if (string.IsNullOrEmpty(selectedTag))
        {
            Debug.LogError($"{gameObject.name}: Selected drop tag is null or empty!");
            return;
        }
    
        if (Random.value <= dropChance)
        {
            Debug.Log($"Spawning drop with tag: {selectedTag}");
            GameObject drop = ObjectPool.Instance.SpawnFromPool(selectedTag, transform.position, Quaternion.identity);
            if (drop != null)
            {
                IPoolable poolable = drop.GetComponent<IPoolable>();
                if (poolable != null)
                {
                    poolable.PoolTag = selectedTag;
                    poolable.OnSpawn();
                }
            }
            else
            {
                Debug.LogError($"Failed to spawn from pool with tag: {selectedTag}");
            }
        }
    }

    public virtual void DisableCollider()
    {
        col.enabled = false;
    }

    public virtual void DestroyEnemy()
    {
        Destroy(gameObject);
    }

    protected virtual void OnDrawGizmosSelected()
    {
        if (groundCheckPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(groundCheckPoint.position, groundCheckPoint.position + Vector3.down * groundCheckDistance);
        }
        if (wallCheckPoint != null)
        {
            Gizmos.color = Color.red;
            Vector3 direction = faceRight ? Vector3.right : Vector3.left;
            Gizmos.DrawLine(wallCheckPoint.position, wallCheckPoint.position + direction * wallCheckDistance);
        }
    }
}
