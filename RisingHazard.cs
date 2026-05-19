using UnityEngine;

public class RisingHazard : MonoBehaviour
{
    [Header("Movement Settings")]
    public float riseSpeed = 0.3f; // How fast the hazard moves up. Keep it slow!

    void Update()
    {
        // Only rise if the game is active (not paused, not won)
        if (GameManager.Instance != null && GameManager.Instance.isGameActive)
        {
            // Move slowly upward on the Y-axis every frame
            transform.Translate(Vector3.up * riseSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player was caught by the rising temple hazard!");
            
            // Deduct a life via your GameManager
            GameManager.Instance.LoseLife();
            
            // FIXED: Access your PlayerController and call its built-in Respawn function!
            PlayerController controller = other.GetComponent<PlayerController>();
            if (controller != null)
            {
                controller.Respawn();
            }
        }
    }
}