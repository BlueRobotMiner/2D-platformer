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
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetState();
        }

        SceneManager.LoadScene("level1");
    }
    public void ReturnToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}