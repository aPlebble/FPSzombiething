using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public int score { get; private set; }
    public int scoreRT { get; private set; }
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI scoreRTText;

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
        ResetScore();

        // Ensure UI references are assigned every time the scene loads
        StartCoroutine(DelayedReassignScoreUI());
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
        StartCoroutine(DelayedReassignScoreUI());
    }

    private IEnumerator DelayedReassignScoreUI()
    {
        // Wait a short time to ensure the UI elements exist before trying to find them
        yield return new WaitForSeconds(0.1f);

        ReassignScoreUIReferences();
        UpdateScoreUI();
    }

    public void ResetScore()
    {
        score = 0;
        scoreRT = 0;
        UpdateScoreUI();
    }

    public void AddScore(int points)
    {
        score += points;
        scoreRT += points;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score.ToString();
        }
        if (scoreRTText != null)
        {
            scoreRTText.text = "Score: " + scoreRT.ToString();
        }
    }

    public void ReassignScoreUIReferences()
    {
        scoreRTText = GameObject.Find("ScoreRTText")?.GetComponent<TextMeshProUGUI>();

        if (scoreRTText == null)
        {
            Debug.Log("ScoreRTText UI element not found! Ensure it is named correctly in the scene.");
        }
    }
}
