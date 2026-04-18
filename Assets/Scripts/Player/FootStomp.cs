using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class FootStomp : MonoBehaviour
{
    private PlayerController player;
    [HideInInspector] public bool isOnLadder;

    void Start()
    {
        player = GetComponentInParent<PlayerController>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            EnemyController enemy = other.GetComponent<EnemyController>();
            if (enemy == null) return;

            int healthBefore = enemy.currentHealth;
            enemy.TakeDamage(1, player.transform.position);

            if (enemy.currentHealth <= 0 && healthBefore > 0)
            {
                player.StompEnemy(other.gameObject);
            }
        }

        if (other.gameObject.layer == LayerMask.NameToLayer("Ladder"))
        {
            isOnLadder = true;
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Ladder"))
        {
            isOnLadder = false;
        }
    }
}
