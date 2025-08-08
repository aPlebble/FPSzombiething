using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class UpgradeStatsManager : MonoBehaviour
{
    public static UpgradeStatsManager instance;

    public float damage { get; private set; }
    public float Walkspeed { get; private set; }
    public float Sprintspeed { get; private set; }
    public float firerate { get; private set; }

    public TextMeshProUGUI damageText; // Reference to UI text
    public TextMeshProUGUI WalkSpeedText;  // Reference to UI text
    public TextMeshProUGUI SprintSpeedText;  // Reference to UI text
    public TextMeshProUGUI firerateText; // Reference to UI text

    private GunFiring gunFiring;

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
        }
    }

    private void Start()
    {
        gunFiring = FindAnyObjectByType<GunFiring>();
        ResetStats();
        // Ensure UI references are assigned every time the scene loads
        StartCoroutine(DelayedReassignStatsUI());
    }
    public void ResetStats()
    {
        damage = 10f;  // Starting damage
        Walkspeed = 5f;  // Starting walkspeed
        Sprintspeed = 10f;  // Starting sprintspeed
        firerate = 25f; // Starting firerate
        UpdateUpgradeStatsUI();
    }

    public void AddDamage(float value) 
    {
        damage += value;
        UpdateUpgradeStatsUI();
    }

    public void AddWalkSpeed(float value)
    {
        Walkspeed += value;
        UpdateUpgradeStatsUI();
    }
    public void AddSprintSpeed(float value)
    {
        Sprintspeed += value;
        UpdateUpgradeStatsUI();
    }


    public void AddFirerate(float value)
    {
        firerate += value;
        UpdateUpgradeStatsUI();
    }

    public void UpdateUpgradeStatsUI()
    {
        if (damageText != null)
        {
            if (damage >= 20)
            {
                damageText.text = "Damage: " + damage.ToString() + " (MAX)";
            }
            else
            {
                damageText.text = "Damage: " + damage.ToString();
            }
        }
        if (WalkSpeedText != null)
        {
            if (Walkspeed >= 10)
            {
                WalkSpeedText.text = "WalkSpeed: " + Walkspeed.ToString() + " (MAX)";
            }
            else
            {
                WalkSpeedText.text = "WalkSpeed: " + Walkspeed.ToString();
            }
        }
        if (SprintSpeedText != null)
        {
            if (Sprintspeed >= 15)
            {
                SprintSpeedText.text = "SprintSpeed: " + Walkspeed.ToString() + " (MAX)";
            }
            else
            {
                SprintSpeedText.text = "SprintSpeed: " + Walkspeed.ToString();
            }
        }
        if (firerateText != null)
        {
            if (gunFiring.FireCooldown <= 0.1f)

                firerateText.text = "Firerate: " + firerate.ToString() + " (MAX)";
            else
            {
                firerateText.text = "Firerate: " + firerate.ToString();
            }
            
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
        StartCoroutine(DelayedReassignStatsUI());
    }

    private IEnumerator DelayedReassignStatsUI()
    {
        // Wait a short time to ensure the UI elements exist before trying to find them
        yield return new WaitForSeconds(0.1f);

        ReassignStatsUIReferences();
        UpdateUpgradeStatsUI();
    }

    public void ReassignStatsUIReferences()
    {
        damageText = GameObject.Find("DamageText")?.GetComponent<TextMeshProUGUI>();
        WalkSpeedText = GameObject.Find("WalkSpeedText")?.GetComponent<TextMeshProUGUI>();
        SprintSpeedText = GameObject.Find("SprintSpeedText")?.GetComponent<TextMeshProUGUI>();
        firerateText = GameObject.Find("FirerateText")?.GetComponent<TextMeshProUGUI>();

        if (damageText == null)
        {
            Debug.Log("DamageText UI element not found!");
        }
        if (WalkSpeedText == null)
        {
            Debug.Log("WalkSpeedText UI element not found!");
        }
        if (SprintSpeedText == null)
        {
            Debug.Log("SprintSpeedText UI element not found!");
        }
        if (firerateText == null)
        {
            Debug.Log("FirerateText UI element not found!");
        }

        UpdateUpgradeStatsUI(); // Update the UI once found
    }
}
