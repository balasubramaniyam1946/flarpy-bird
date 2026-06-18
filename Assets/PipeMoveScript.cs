using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{
    public float moveSpeed = 5f;
    // When the pipe's X position drops below this number, it deletes itself
    public float deadZone = -25f; 

    void Update()
    {
        // Move the pipe left smoothly
        transform.position = transform.position + (Vector3.left * moveSpeed) * Time.deltaTime;

        // Check if the pipe has crossed past the left side of the screen
        if (transform.position.x < deadZone)
        {
            Destroy(gameObject);
        }
    }
}