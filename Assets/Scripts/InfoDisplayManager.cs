using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InfoDisplayManager : MonoBehaviour
{
    public static InfoDisplayManager Instance { get; private set; }

    [Header("UI References")]
    public GameObject infoPanel;
    public Text infoText;
    public float displayDuration = 2.5f; 

    private Coroutine currentCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        infoPanel?.SetActive(false);
    }

    public void ShowInfo(string message)
    {
        if (infoPanel == null || infoText == null) return;

        if (currentCoroutine != null)
            StopCoroutine(currentCoroutine);

        infoText.text = message;
        infoPanel.SetActive(true);
        currentCoroutine = StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSecondsRealtime(displayDuration); 
        infoPanel.SetActive(false);
        currentCoroutine = null;
    }
}