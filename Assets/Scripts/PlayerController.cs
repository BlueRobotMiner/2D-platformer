using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class PlayerController : MonoBehaviour 
{
    public float moveSpeed = 5f;
    public float jumpForce = 12f;
    
    private Rigidbody2D rb;
    private bool isGrounded = false;
    private int score = 0;
    private int health = 100;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI scoreText;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        UpdateUI();
    }
    
    void Update()
    {
        // Horizontal movement
        float moveInput = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
        
        // Jumping
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(10);
        }
    }
    
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            score += 10;
            Destroy(other.gameObject);
            UpdateUI();
        }
    }
    void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log("Health: " + health);
        UpdateUI();
        
        if (health <= 0)
        {
            Debug.Log("Player died!");
            // Load game over scene here
            GameOver();
        }
    }
        void GameOver()
    {
        // Save score before loading GameOver scene
        PlayerPrefs.SetInt("FinalScore", score);
        SceneManager.LoadScene("GameOver");
    }

        void UpdateUI()
    {
        healthText.text = "Health: " + health;
        scoreText.text = "Score: " + score;
    }
}