using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.SocialPlatforms.Impl;

public class WaveManager : MonoBehaviour
{
    public static WaveManager instance;
    public TextMeshProUGUI waveText; // Reference to UI text
    public int waveNumber { get; private set; }
    public TextMeshProUGUI waveRTText; // Reference to UI text
    public int waveNumberRT { get; private set; }

    private void Start()
    {
        ResetWave();

        // Ensure UI references are assigned every time the scene loads
        StartCoroutine(DelayedReassignWaveUI());
    }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    
    }
    public void IncrementWave()
    {
        waveNumber++;
        UpdateWaveUI();
    }
    
    public void ResetWave()
    {
        waveNumber = 0;
        UpdateWaveUI();
    }
    private void UpdateWaveUI()
    { 
        if (waveText != null)
        {
            waveText.text = "Wave: " + waveNumber.ToString();
        }
        if (waveRTText != null)
        {
            waveRTText.text = "Wave: " + waveNumber.ToString();
        }
    }
    public void ReassignWaveUIReferences()
    {
        waveRTText = GameObject.Find("WaveRTText")?.GetComponent<TextMeshProUGUI>();

        if (waveRTText == null)
        {
            Debug.Log("waveRTText UI element not found! Ensure it is named correctly in the scene.");
        }
    }
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(DelayedReassignWaveUI());
    }

    private IEnumerator DelayedReassignWaveUI()
    {
        // Wait a short time to ensure the UI elements exist before trying to find them
        yield return new WaitForSeconds(0.1f);

        ReassignWaveUIReferences();
        UpdateWaveUI();
    }
}
