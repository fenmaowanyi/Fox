using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCollisionDetector : MonoBehaviour
{
    private PlayerController player;

    void Start()
    {
        player = GetComponent<PlayerController>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (((1 << collision.gameObject.layer) & player.enemyLayer) == 0)
            return;

        if (player.CurrentState == player.DeadState || player.CurrentState == player.HurtState)
            return;

        if (player.rb.velocity.y <= 0.1f && collision.contacts[0].normal.y > 0.5f)
        {
            return;
        }

        if (player.justStomped) return;

        Vector2 enemyPos = collision.transform.position;
        player.TakeDamage(1, enemyPos);
    }
}
