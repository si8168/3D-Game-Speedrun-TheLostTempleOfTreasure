using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float turnSpeed = 150f;

    // Logic for the Checkpoint System
    private Vector3 respawnPoint;
    private Rigidbody rb;

    [Header("Animation Setup")]
    // UPDATED: Changed from 'Animation' to 'Animator' to communicate with your new controller file
    public Animator anim;

    void Start()
    {
        respawnPoint = transform.position;
        rb = GetComponent<Rigidbody>();

        // Automatically find the modern Animator component down your child mesh tree if not assigned
        if (anim == null)
        {
            anim = GetComponentInChildren<Animator>();
        }
    }

    void Update()
    {
        // REQUIREMENT: Input.GetAxis()
        float moveInput = Input.GetAxis("Vertical");
        float turnInput = Input.GetAxis("Horizontal");

        // REQUIREMENT: transform.Translate() for movement
        transform.Translate(Vector3.forward * moveInput * moveSpeed * Time.deltaTime);
        transform.Rotate(Vector3.up * turnInput * turnSpeed * Time.deltaTime);

        // MODERN PARAMETER ENGAGEMENT ENGINE
        if (anim != null)
        {
            // If moveInput or turnInput is not zero, it means a key is being pressed!
            bool isMoving = (moveInput != 0 || turnInput != 0);
            
            // This checks/unchecks the 'isMoving' parameter box on your new flowchart grid
            anim.SetBool("isMoving", isMoving);
        }
    }

    // This is called by the Checkpoint script to save a new location
    public void UpdateCheckpoint(Vector3 newPos)
    {
        respawnPoint = newPos;
    }

    // This is called when the player hits an obstacle and loses a life
    public void Respawn()
    {
        transform.position = respawnPoint;
        
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}