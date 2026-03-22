using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverController : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    
    void Start()
    {
        if (GameManager.Instance != null)
        {
            int finalScore = GameManager.Instance.CurrentScore; 
            scoreText.text = "Final Score: " + finalScore;
        }
    }
    public void Retry()
    {
        // Step 5: Reset the coins (even if we are about to load the scene, 
        // the assignment wants to see this method called).
        if (CoinPoolManager.Instance != null)
        {
            CoinPoolManager.Instance.ResetAllCoins();
        }

        // Step 11: Reset the Game State (Score/Health)
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetState(); 
        }

        // Load the level fresh
        SceneManager.LoadScene("level1");
    }
    public void ReturnToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}