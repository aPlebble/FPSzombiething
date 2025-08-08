
using UnityEngine;

public class Entity : MonoBehaviour
{
    public float startingHealth;
    [HideInInspector] public float health;

    public float Health
    {
        get
        {
            return health;
        }
        set
        {
            health = value;
            Debug.Log("ZOMBIE HP = " + health);

            if (health <= 0f)
            {
                ScoreManager.instance.AddScore(10); // Adds 10 points
                CoinsManager.instance.AddCoins(100); // Add 100 coins to the player
                Destroy(gameObject); // Destroy the entity
            }
        }
    }
    void Update()
    {
        
    }
    void Start()
    {
        Health = startingHealth;
    }
}