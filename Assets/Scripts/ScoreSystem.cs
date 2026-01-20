using UnityEngine;

public class Scoresystem : MonoBehaviour
{
    int hits = 0;

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Obstacle"))
        {
            hits++;
            Debug.Log("Hit an Obstacle " + other.gameObject.name);
            Debug.Log("You hit " + hits + "Times");
        }
        
    }
}
