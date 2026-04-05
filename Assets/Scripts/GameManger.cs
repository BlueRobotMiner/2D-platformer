using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public event Action<int> onScoreChanged;
    public event Action<int> onHealthChanged;
    public event Action onGameOver;

    private int score = 0;
    private int health = 100;
    public int CurrentScore => score;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddScore(int points)
    {
        score += points;
        onScoreChanged?.Invoke(score);
            Debug.Log($"Score updated: {score}");
    }
    public void TakeDamage(int damage)
    {
        health -= damage;
        // Clamp health so it doesn't show negative numbers in the UI
        health = Mathf.Max(health, 0); 
        
        onHealthChanged?.Invoke(health);

        // The ONLY place Game Over is triggered: when health reaches zero
        if (health <= 0)
        {
            Debug.Log("Health reached zero. Triggering Game Over event.");
            TriggerGameOver();
        }
    }

    private void TriggerGameOver()
    {
        onGameOver?.Invoke();
    }
    // Inside GameManager.cs
    public void ResetState()
    {
        score = 0;
        health = 100;

        // Notify any listeners (like UIManager) that the values have reset so they can update the display accordingly 
        onScoreChanged?.Invoke(score);
        onHealthChanged?.Invoke(health);
        Debug.Log("Game Reset: Score, Health, and Coins restored.");
    }
    public int GetScore()
    {
        return score;
    }
}