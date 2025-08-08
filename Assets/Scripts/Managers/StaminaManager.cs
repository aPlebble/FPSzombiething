using UnityEngine;
using UnityEngine.UI;

public class StaminaManager : MonoBehaviour
{
    public Image staminaBar; // Reference to the Image that fills the stamina bar
    private PlayerMovement playerMovement;

    void Start()
    {
        // Find and reference the PlayerMovement script
        playerMovement = Object.FindFirstObjectByType<PlayerMovement>();

        // Find the stamina bar if not manually assigned in the inspector
        if (staminaBar == null)
        {
            staminaBar = GameObject.Find("Cyan").GetComponent<Image>(); // Assuming the stamina bar object is named "Cyan"
        }
    }

    void Update()
    {
        if (playerMovement != null)
        {
            // Update the fill amount of the stamina bar based on current stamina
            staminaBar.fillAmount = playerMovement.currentStamina / playerMovement.maxStamina;
        }
    }
}
