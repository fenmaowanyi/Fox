using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cherry : MonoBehaviour,IPoolable
{
    public string PoolTag { get; set; }
    public int scoreValue = 50;
    public int healAmount = 1;
    public float pickupDelay = 0.2f;

    private Animator animator;
    private Collider2D col;
    private bool isPickedUp = false;
    private bool canPickup;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        col = GetComponent<Collider2D>();
    }

    public void OnSpawn()
    {
        isPickedUp = false;
        col.enabled = true;


        StartCoroutine(EnablePickupAfterDelay());
    }

    private IEnumerator EnablePickupAfterDelay()
    {
        yield return new WaitForSeconds(pickupDelay);
        canPickup = true;
    }

    public void OnReturnToPool() { }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isPickedUp) return;
        if (!canPickup) return;

        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            isPickedUp = true;
            col.enabled = false;

            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player != null)
            {
                GameManager.Instance?.AddScore(scoreValue);

                AudioManager.Instance?.PlaySFX(AudioManager.Instance.cherryPickupClip);

                if (player.currentHealth < player.maxHealth)
                {
                    player.Heal(healAmount);
                }

                // 播放拾取音效或特效（可选）
                // AudioSource.PlayClipAtPoint(pickupSound, transform.position);
            }

            if (animator != null)
            {
                animator.SetTrigger("Pickup");
            }
            else
            {
                ReturnToPool();
            }
        }
    }

    private void ReturnToPool()
    {
        if (!string.IsNullOrEmpty(PoolTag) && ObjectPool.Instance != null)
        {
            ObjectPool.Instance.ReturnToPool(PoolTag, gameObject);
        }
        else
        {
            Debug.LogWarning($"Cherry {gameObject.name} has no PoolTag, destroying.");
            Destroy(gameObject);
        }
    }
}
