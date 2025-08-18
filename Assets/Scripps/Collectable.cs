using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectable : MonoBehaviour
{
    // Called when another collider enters this object's collider
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if the colliding object has the "Player" tag
        if (collision.CompareTag("Player"))
        {
            Debug.Log("collided with player!");
            // Destroy this collectable object
            Destroy(gameObject);
            GameManager.instance.increaseScore(); // Increase the score in the GameManager
        }
    }
}