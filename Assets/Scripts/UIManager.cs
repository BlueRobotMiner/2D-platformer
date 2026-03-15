using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI healthText;

    private void OnEnable()
    {
        // Subscribe to the GameManager's events when this script is turned on
        if (GameManager.Instance != null)
        {
            GameManager.Instance.onScoreChanged += UpdateScore;
            GameManager.Instance.onHealthChanged += UpdateHealth;
            GameManager.Instance.onGameOver += HandleGameOver;
        }
    }

    private void OnDisable()
    {
        // Unsubscribe from the events when this script is turned off or destroyed
        // This is critical to prevent memory leaks and "MissingReferenceExceptions"
        if (GameManager.Instance != null)
        {
            GameManager.Instance.onScoreChanged -= UpdateScore;
            GameManager.Instance.onHealthChanged -= UpdateHealth;
            GameManager.Instance.onGameOver -= HandleGameOver;
        }
    }

    // These methods match the exact signatures required by the GameManager's Actions
    private void UpdateScore(int newScore)
    {
        scoreText.text = "Score: " + newScore;
    }

    private void UpdateHealth(int newHealth)
    {
        healthText.text = "Health: " + newHealth;
    }

    private void HandleGameOver()
    {
        // Ensure you have a scene named exactly "GameOver" in your Build Settings
        SceneManager.LoadScene("GameOver");
    }
}