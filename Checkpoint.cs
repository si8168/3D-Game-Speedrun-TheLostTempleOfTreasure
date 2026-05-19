using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Audio Settings")]
    // This creates the slot for your checkpoint sound file
    public AudioClip checkpointSound; 
    
    private AudioSource speaker;

    [Header("Visual Collection Setup")]
    // NEW FIELD: Drag your child treasure chest/sprite object into this slot in the inspector!
    public GameObject treasureVisual;

    void Start()
    {
        // This finds the Audio Source component on the Checkpoint object
        speaker = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Requirement: Checkpoint System
        if (other.CompareTag("Player"))
        {
            // 1. Play the checkpoint sound
            if (speaker != null && checkpointSound != null)
            {
                speaker.PlayOneShot(checkpointSound);
            }

            // 2. Tell the player to save this specific spot
            other.GetComponent<PlayerController>().UpdateCheckpoint(transform.position);
            
            Debug.Log("Checkpoint Reached! New respawn point set.");
            
            // 3. Visual feedback: Turn the checkpoint green (fallback baseline component check)
            Renderer rend = GetComponent<Renderer>();
            if (rend != null)
            {
                rend.material.color = Color.green;
            }

            // 4. NEW LOGIC: Make the treasure item vanish instantly upon collection!
            if (treasureVisual != null)
            {
                treasureVisual.SetActive(false);
            }
        }
    }
}