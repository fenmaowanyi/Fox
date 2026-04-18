using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerDeadZoneTrigger : MonoBehaviour
{
    private PlayerController player;

    [SerializeField] private LayerMask deadLayer;

    void Start()
    {
        player = GetComponent<PlayerController>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & deadLayer) != 0)
        {
            player.Die();
        }
    }
}
