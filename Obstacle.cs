using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float speed = 2f;
    public float distance = 5f;
    
    [Header("Movement Direction")]
    [Tooltip("Check this box to make this specific wall slide in the opposite direction.")]
    public bool moveInOppositeDirection = false;

    private Vector3 startPos;

    void Start()
    {
        // Remember where the cube started
        startPos = transform.position;
    }

    void Update()
    {
        // This makes the cube slide back and forth automatically
        float movement = Mathf.PingPong(Time.time * speed, distance);
        
        // If the box is checked, subtract the math instead of adding it
        if (moveInOppositeDirection)
        {
            transform.position = new Vector3(startPos.x - movement, startPos.y, startPos.z);
        }
        else
        {
            transform.position = new Vector3(startPos.x + movement, startPos.y, startPos.z);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // 1. Tell the GameManager to reduce the life count
            GameManager.Instance.LoseLife();
            
            // 2. Get the PlayerController component from the player we hit and call Respawn
            PlayerController playerScript = collision.gameObject.GetComponent<PlayerController>();
            if (playerScript != null)
            {
                playerScript.Respawn();
            }

            Debug.Log("Player hit an obstacle! Life lost and respawned.");
        }
    }
}