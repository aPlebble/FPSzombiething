using UnityEngine;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{
    public Image healthBar; // Reference to the UI Image representing the health bar
    private PlayerHealth playerHealth;

    void Start()
    {
        // Find the Player GameObject and get the PlayerHealth component
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth == null)
            {
                Debug.LogError("PlayerHealth component not found on the Player GameObject.");
            }
        }
        else
        {
            Debug.LogError("Player GameObject not found in the scene.");
        }
    }

    void Update()
    {
        if (playerHealth != null)
        {
            // Update the health bar fill amount based on player's health
            healthBar.fillAmount = playerHealth.playerhealth / 100f;
        }
    }
}