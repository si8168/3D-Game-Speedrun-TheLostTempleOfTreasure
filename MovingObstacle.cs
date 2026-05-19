using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    public float distance = 5f;
    public float speed = 2f;
    private Vector3 startPos;

    void Start() => startPos = transform.position;

    void Update()
    {
        // Moves the obstacle back and forth automatically
        float newZ = Mathf.PingPong(Time.time * speed, distance);
        transform.position = new Vector3(startPos.x, startPos.y, startPos.z + newZ);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameManager.Instance.LoseLife();
            // Requirement: Sound Effect (We will add the audio trigger here next)
        }
    }
}