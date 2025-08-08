using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class CoinsManager : MonoBehaviour
{
    public static CoinsManager instance;

    public int coins { get; private set; }
    public int coinsRT { get; private set; }
    public TextMeshProUGUI coinsRTText; // Reference to UI text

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

    private void Start()
    {
        ResetCoins();

        // Ensure UI references are assigned every time the scene loads
        StartCoroutine(DelayedReassignCoinsUI());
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
        StartCoroutine(DelayedReassignCoinsUI());
    }

    private IEnumerator DelayedReassignCoinsUI()
    {
        // Wait a short time to ensure the UI elements exist before trying to find them
        yield return new WaitForSeconds(0.1f);

        ReassignCoinsUIReferences();
        UpdateCoinsUI();
    }

    public void ResetCoins()
    {
        coins = 0;
        coinsRT = 0;
        UpdateCoinsUI();
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        UpdateCoinsUI();
    }

    private void UpdateCoinsUI()
    {
        if (coinsRTText != null)
        {
            coinsRTText.text = "Coins: " + coins.ToString();
        }
    }

    public void ReassignCoinsUIReferences()
    {
        coinsRTText = GameObject.Find("CoinsRTText")?.GetComponent<TextMeshProUGUI>();

        if (coinsRTText == null)
        {
            Debug.Log("CoinsRTText UI element not found! Ensure it is named correctly in the scene.");
        }
    }
    public void SpendCoins(int amount)
    {
        if (coins >= amount)
        {
            coins -= amount;
            UpdateCoinsUI();
        }
    }
}
