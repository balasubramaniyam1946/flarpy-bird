using UnityEngine;

public class Birdscript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStrength = 14f; // Slightly increased for better game feel
    public bool birdIsAlive = true;

    void Update()
    {
        // Only jump if the space bar is pressed AND the bird hasn't crashed yet
        if (Input.GetKeyDown(KeyCode.Space) && birdIsAlive) 
        {
            if (myRigidbody != null)
            {
                myRigidbody.linearVelocity = Vector2.up * flapStrength;
            }
            else
            {
                Debug.LogWarning("You forgot to drag the Rigidbody2D into the My Rigidbody slot!");
            }
        }  
    }

    // Runs automatically the moment the bird bumps into a pipe collider
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (birdIsAlive)
        {
            birdIsAlive = false;
            Debug.Log("Game Over!");
            
            // Turn off the collider so the bird drops cleanly instead of getting stuck on top of the pipe
            if (GetComponent<Collider2D>() != null)
            {
                GetComponent<Collider2D>().enabled = false;
            }
        }
    }
}