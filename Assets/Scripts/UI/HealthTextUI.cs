using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthTextUI : MonoBehaviour
{
    private Text healthText;

    void Start()
    {
        healthText = GetComponent<Text>();
        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.OnHealthChanged += UpdateHealthText;
            UpdateHealthText(PlayerController.Instance.currentHealth, PlayerController.Instance.maxHealth);
        }
    }

    void UpdateHealthText(int current, int max)
    {
        healthText.text = $"{current} / {max}";
    }

    void OnDestroy()
    {
        if (PlayerController.Instance != null)
            PlayerController.Instance.OnHealthChanged -= UpdateHealthText;
    }
}
