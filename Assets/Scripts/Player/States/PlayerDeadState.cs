using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Cinemachine;

public class PlayerDeadState : PlayerState
{
    private float respawnDelay = 3f;
    private float timer;
    private bool hasRespawned;

    public PlayerDeadState(PlayerController player) : base(player) { }

    public override void Enter()
    {
        timer = respawnDelay;
        hasRespawned = false;

        player.animator.SetTrigger("Die");
        player.rb.velocity = new Vector2(0f, 5f);
        player.col.enabled = false;
        player.rb.simulated = true;
        player.GetComponentInChildren<BoxCollider2D>().enabled = false;

        var cinemachineCam = Object.FindObjectOfType<Cinemachine.CinemachineVirtualCamera>();
        if (cinemachineCam != null)
            cinemachineCam.Follow = null;

        AudioManager.Instance?.PlaySFX(AudioManager.Instance.deathClip);
    }

    public override void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f && !hasRespawned)
        {
            hasRespawned = true;
            GameManager.Instance?.RespawnPlayer();
        }
    }
    public override void Exit()
    {
        player.animator.ResetTrigger("Die");
    }
}
