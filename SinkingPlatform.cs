using UnityEngine;
using System.Collections;

// FIXED: Changed class name from BlinkingPlatform to SinkingPlatform to match your file name!
public class SinkingPlatform : MonoBehaviour
{
    [Header("Timing Settings")]
    public float solidTime = 2.0f;    // How long the player can safely stand on it
    public float vanishedTime = 1.5f; // How long it disappears for
    
    private MeshRenderer meshRenderer;
    private Collider platformCollider;

    void Start()
    {
        // Grab the visibility and collision components automatically
        meshRenderer = GetComponent<MeshRenderer>();
        platformCollider = GetComponent<Collider>();
        
        // Start the infinite blinking loop
        StartCoroutine(BlinkSequence());
    }

    IEnumerator BlinkSequence()
    {
        while (true)
        {
            // Platform is solid and visible
            meshRenderer.enabled = true;
            platformCollider.enabled = true;
            yield return new WaitForSeconds(solidTime);

            // Platform vanishes (sinks/collapses)
            meshRenderer.enabled = false;
            platformCollider.enabled = false;
            yield return new WaitForSeconds(vanishedTime);
        }
    }
}