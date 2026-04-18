using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Checkpoint : MonoBehaviour
{
    public bool isActivated = false;

    public string infoMessage = "存档点已激活";

    private bool triggered = false;


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;
        if (other.CompareTag("Player"))
        {
            triggered = true;
            ActivateCheckpoint();
        }
    }

    private void ActivateCheckpoint()
    {
        isActivated = true;

        GameManager.Instance?.SaveCheckpointProgress();

        if (!string.IsNullOrEmpty(infoMessage))
        {
            InfoDisplayManager.Instance?.ShowInfo(infoMessage);
        }

        Debug.Log($"存档点已激活：{transform.position}");
    }
}

