using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class DeathScreenManager : MonoBehaviour
{
    private WaveManager WaveManager;
    private ScoreManager ScoreManager;
    public GameObject deathScreenPanel; // Reference to the death screen panel
    public TMP_Text scoreText; // Reference to the score text
    public TMP_Text waveText; // Reference to the wave text
    public GameObject playerObject; // Reference to the player object

    private GunFiring gunFiring; // Reference to gun firing script
    private Gun_Damage gunDamage; // Reference to gun damage script
    private PlayerHealth playerHealth; // Reference to health script

    private void Start()
    {
        deathScreenPanel.SetActive(false); // Hide the death screen at the start

        // Get references to gun scripts and health from the player object
        if (playerObject != null)
        {
            gunFiring = playerObject.GetComponentInChildren<GunFiring>(); // Correctly reference the GunFiring script
            gunDamage = playerObject.GetComponentInChildren<Gun_Damage>(); // Reference the Gun_Damage script
            playerHealth = playerObject.GetComponent<PlayerHealth>(); // Reference the Health script
        }
    }

    private void Update()
    {
        Debug.Log("Update is running");
        // Check player health
        if (playerHealth != null && playerHealth.playerhealth <= 0f)
        {
            ShowDeathScreen(); // Show the death screen if player health is 0 or below
        }
    }

    public void ShowDeathScreen()
    {
        Debug.Log("ShowDeathScreen called");
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        deathScreenPanel.SetActive(true);
        scoreText.text = "Score: " + ScoreManager.instance.score;
        waveText.text = "Wave: " + WaveManager.instance.waveNumber;

        // Disable gun scripts
        if (gunFiring != null) gunFiring.enabled = false;
        if (gunDamage != null) gunDamage.enabled = false;
    }

    public void RestartGame()
    {
        // Re-enable gun scripts before restarting
        if (gunFiring != null) gunFiring.enabled = true;
        if (gunDamage != null) gunDamage.enabled = true;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Restart the current scene
        WaveManager.instance.ResetWave();
        ScoreManager.instance.ResetScore();
        CoinsManager.instance.ResetCoins();
        // Reassign scoreRTText after scene reload
        StartCoroutine(FindScoreTextAfterLoad());
        StartCoroutine(FindWaveTextAfterLoad());
        StartCoroutine(FindCoinsTextAfterLoad());
        // Reassign waveRTText after scene reload
        Debug.Log("GAME HAS RESTARTED...");

    }

    public void MainMenu()
    {
        SceneManager.LoadScene(0); // Load the main menu scene
        WaveManager.instance.ResetWave();
        ScoreManager.instance.ResetScore();
        CoinsManager.instance.ResetCoins();
        // Reassign scoreRTText after scene reload
        StartCoroutine(FindScoreTextAfterLoad());
        StartCoroutine(FindWaveTextAfterLoad());
        StartCoroutine(FindCoinsTextAfterLoad());
        // Reassign waveRTText after scene reload
    }
    private IEnumerator FindScoreTextAfterLoad()
    {
        yield return new WaitForSeconds(0.1f);

        ScoreManager.instance.ReassignScoreUIReferences();
    }
    private IEnumerator FindWaveTextAfterLoad()
    {
        yield return new WaitForSeconds(0.1f);

        WaveManager.instance.ReassignWaveUIReferences();
    }
    private IEnumerator FindCoinsTextAfterLoad()
    {
        yield return new WaitForSeconds(0.1f);

        CoinsManager.instance.ReassignCoinsUIReferences();
    }
}