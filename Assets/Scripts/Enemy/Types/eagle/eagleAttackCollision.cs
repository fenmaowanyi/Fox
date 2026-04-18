using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class eagleAttackCollision : MonoBehaviour
{
    private eagleController eagle;

    void Start()
    {
        eagle = GetComponent<eagleController>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (eagle.CurrentState != eagle.DiveAttackState) return;

        if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            PlayerController playerCtrl = collision.gameObject.GetComponent<PlayerController>();

            if (playerCtrl != null)
            {
                playerCtrl.TakeDamage(1, transform.position);

                eagle.DiveAttackState.OnHitPlayer();
            }
        }
    }
}
