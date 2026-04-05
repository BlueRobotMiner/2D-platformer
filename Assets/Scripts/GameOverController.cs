using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverController : MonoBehaviour
{

    public TMP_InputField playerNameInput;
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
    // 1. Get the data while it still exists
    int finalScore = 0;
    if (GameManager.Instance != null)
    {
        finalScore = GameManager.Instance.GetScore();
    }

    string playerName = playerNameInput.text;
    if (string.IsNullOrEmpty(playerName))
    {
        playerName = "Anonymous";
    }

    float completionTime = Time.timeSinceLevelLoad;

    // 2. Save to database BEFORE resetting anything
    if (DatabaseManager.Instance != null)
    {
        DatabaseManager.Instance.SaveHighScore(playerName, finalScore, completionTime);
    }
    else 
    {
        Debug.LogError("DatabaseManager instance is missing!");
    }

    // 3. Now reset the coins and game state
    if (CoinPoolManager.Instance != null)
    {
        CoinPoolManager.Instance.ResetAllCoins();
    }

    if (GameManager.Instance != null)
    {
        GameManager.Instance.ResetState(); 
    }
    
    SceneManager.LoadScene("level1");
}
public void ReturnToMenu()
{
    // 1. Safely get the score
    int finalScore = 0;
    if (GameManager.Instance != null)
    {
        finalScore = GameManager.Instance.GetScore();
    }
    else
    {
        Debug.LogWarning("GameManager instance was null when trying to return to menu.");
    }

    // 2. Handle Player Name
    string playerName = "Anonymous";
    if (playerNameInput != null && !string.IsNullOrEmpty(playerNameInput.text))
    {
        playerName = playerNameInput.text;
    }

    float completionTime = Time.timeSinceLevelLoad;

    // 3. Safely Save
    if (DatabaseManager.Instance != null)
    {
        DatabaseManager.Instance.SaveHighScore(playerName, finalScore, completionTime);
    }
    else
    {
        Debug.LogError("DatabaseManager is missing! High score not saved.");
    }

    // 4. Load Scene
    SceneManager.LoadScene("MainMenu");
}
}