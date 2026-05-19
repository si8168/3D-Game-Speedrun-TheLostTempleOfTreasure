using UnityEngine;

public class FinishLine : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioClip winSound; 
    // NEW: Drag your MusicPlayer/Background Music object here
    public AudioSource backgroundMusic; 
    
    private AudioSource speaker;

    [Header("UI Elements")]
    // NEW: Drag your FinishMenuPanel here
    public GameObject finishMenuUI;

    void Start()
    {
        speaker = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Something touched the finish line: " + other.name);

        if (other.CompareTag("Player"))
        {
            // Stop the player's movement immediately
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.isKinematic = true;
            }

            // NEW: Stop the background music so the win sound is clear
            if (backgroundMusic != null)
            {
                backgroundMusic.Stop();
            }

            // Play the "Win" sound
            if (speaker != null && winSound != null)
            {
                speaker.PlayOneShot(winSound);
            }

            // NEW: Show the Congratulations message
            if (finishMenuUI != null)
            {
                finishMenuUI.SetActive(true);
            }

            // Tell the GameManager the race is over
            GameManager.Instance.CompleteGame();
            Debug.Log("SUCCESS: Player reached the finish!");
        }
    }
}