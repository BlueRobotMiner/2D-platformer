using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void LoadGameScene()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetState();
        }
        
        SceneManager.LoadScene("level1");
    }
    
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game is exiting..."); 
    }

    public void LoadHighScores()
    {
        SceneManager.LoadScene("HighScores");
    }
}