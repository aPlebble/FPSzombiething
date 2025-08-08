using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class ZombieSpawner : MonoBehaviour
{
    public GameObject zombiePrefab; // The zombie prefab to spawn
    public Transform player; // Reference to the player
    public float spawnRadiusMin = 10f; // Minimum distance from the player to spawn
    public float spawnRadiusMax = 20f; // Maximum distance from the player to spawn
    public int maxZombies = 10; // Maximum number of zombies allowed in the scene
    public int waveNumber = 1; // Current wave number
    [HideInInspector] public bool waveInProgress = false; // To track if a wave is currently in progress
    private WaveManager waveManager;
    private Entity entity;

    private void Start()
    {
        SpawnInitialZombies(); // Spawn the initial wave of zombies
        waveManager = FindAnyObjectByType<WaveManager>();
    }

    private void Update()
    {
        if (!waveInProgress)
        {
            int currentZombieCount = GameObject.FindGameObjectsWithTag("Zombie").Length;
            if (currentZombieCount == 0) // Check if no zombies are left
            {
                waveManager?.IncrementWave();
                Debug.Log("All zombies defeated. Starting next wave...");
                StartCoroutine(WaitForNextWave());
            }
        }
    }

    void SpawnInitialZombies()
    {
        Debug.Log("Spawning initial zombies...");
        for (int i = 0; i < maxZombies; i++)
        {
            Vector3 spawnPosition = GetRandomNavMeshPosition();
            if (spawnPosition != Vector3.zero)
            {
                Instantiate(zombiePrefab, spawnPosition, Quaternion.identity);
            }
        }
    }

    void SpawnZombiesAroundPlayer()
    {
        Debug.Log("Spawning zombies for wave " + waveNumber);
        for (int i = 0; i < maxZombies; i++)
        {
            Vector3 spawnPosition = GetRandomNavMeshPosition();
            if (spawnPosition != Vector3.zero)
            {
                Instantiate(zombiePrefab, spawnPosition, Quaternion.identity);
            }
        }
    }

    Vector3 GetRandomNavMeshPosition()
    {
        Vector3 randomDirection = Random.insideUnitSphere * spawnRadiusMax;
        randomDirection.y = 0;
        randomDirection = randomDirection.normalized * Random.Range(spawnRadiusMin, spawnRadiusMax);
        Vector3 randomPosition = player.position + randomDirection;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPosition, out hit, spawnRadiusMax, NavMesh.AllAreas))
        {
            return hit.position;
        }
        else
        {
            return Vector3.zero;
        }
    }

    private IEnumerator WaitForNextWave()
    {
        waveInProgress = true;
        Debug.Log("Waiting before starting next wave...");
        yield return new WaitForSeconds(5f);
        waveNumber++; // Increments next wave
        maxZombies = waveNumber * 5; // Increase the number of zombies for the next wave
        entity.health = entity.startingHealth + waveNumber * 10;
        
        SpawnZombiesAroundPlayer();
        Debug.Log("Wave " + waveNumber + " has started!");
        waveInProgress = false;
    }
}