using UnityEngine;
using UnityEngine.AI;

public class ZombieAI : MonoBehaviour
{
    private NavMeshAgent agent;
    private Transform player;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        GameObject playerObject = GameObject.FindWithTag("Player"); // Find the player GameObject

        if (playerObject != null)
        {
            player = playerObject.transform; // Get the transform of the player
        }
        else
        {
            Debug.LogError("Player GameObject not found. Make sure the player has the tag 'Player'.");
        }

        if (agent == null)
        {
            Debug.LogError("NavMeshAgent component not found on the zombie prefab.");
        }
    }

    void Update()
    {
        if (player != null)
        {
            agent.SetDestination(player.position);
        }
    }
}
