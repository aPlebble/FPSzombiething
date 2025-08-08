using UnityEngine;

public class ZombieCollision : MonoBehaviour
{
    public float damageAmount = 20f; // The amount of damage the zombie deals
    private float lastDamageTime; // Track time for interval-based damage
    public float damageInterval = 1f; // Time in seconds between damage ticks


    private void OnTriggerEnter(Collider other)
    {
       
        if (other.CompareTag("Player"))
        {
            Debug.Log("Triggered with Player!");
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damageAmount);
                lastDamageTime = Time.time; // Reset damage timer
            }
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null && Time.time - lastDamageTime >= damageInterval)
            {
                playerHealth.TakeDamage(damageAmount);
                lastDamageTime = Time.time; // Reset damage timer
            }
        }
    }
}
