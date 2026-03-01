using UnityEngine;

public class EnemyPatrolupanddown : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float patrolDistance = 1f;
    
    private Vector3 startPosition;
    private int direction = 1; // 1 = up, -1 = down 
    
    void Start()
    {
        startPosition = transform.position;
    }
    
    void Update()
    {
        // Move in current direction
        transform.position += new Vector3(0, direction * moveSpeed * Time.deltaTime, 0);
        
        // Check if moved too far from start
        float distanceFromStart = Vector3.Distance(startPosition, transform.position);
        
        if (distanceFromStart > patrolDistance)
        {
            direction *= -1; // Reverse direction
        }
    }


}