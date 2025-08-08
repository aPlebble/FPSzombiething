using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public float playerhealth = 100f;  // Player's starting health
    public Image healthBar;            // Reference to the health bar image
    [SerializeField] private GameObject gunObject;  // Reference to gun object
    private MonoBehaviour gunFiringScript;   // Reference to firing script
    private MonoBehaviour gunDamageScript;   // Reference to damage script
    [SerializeField] private GameObject deathScreenUI;  // Reference to death screen UI panel

    void Start()
    {
        if (healthBar == null)
        {
            healthBar = GameObject.Find("Green").GetComponent<Image>();
            StartCoroutine(HealthRegen());
        }
    }

    // This method will reduce health when called
    public void TakeDamage(float damage)
    {
        Debug.Log("Player is taking damage: " + damage);
        playerhealth -= damage;

        // Update health bar fill amount
        healthBar.fillAmount = playerhealth / 100f;

        Debug.Log("Player Health after damage: " + playerhealth);

        if (playerhealth <= 0f)
        {
            OnPlayerDeath();
        }
    }

    public void OnPlayerDeath()
    {
        Debug.Log("Player died!");

        // Disable gun scripts
        if (gunFiringScript != null)
            gunFiringScript.enabled = false;
        if (gunDamageScript != null)
            gunDamageScript.enabled = false;

        // Show death screen
        if (deathScreenUI != null)
        {
            deathScreenUI.SetActive(true);
        }
    }

    // This method restarts game
    public void RestartGame()
    {
        Debug.Log("Game is restarting...");

        // Reset player health
        playerhealth = 100f;

        // Update health bar
        healthBar.fillAmount = playerhealth / 100f;
    }
    IEnumerator HealthRegen()
    {
        while (true)
        {
            if (playerhealth < 100)
            {
                playerhealth += 1;
                healthBar.fillAmount = playerhealth / 100f;
                yield return new WaitForSeconds(1);
            }
            yield return new WaitForSeconds(1);
        }
    }
}