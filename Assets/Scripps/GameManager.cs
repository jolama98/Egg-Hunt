using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{

    public int score;
    public TextMeshProUGUI eggsElem;
    public TextMeshProUGUI timerElem;
    public float timerDuration = 10f;
    private float timeLeft;
    private bool isGameOver;
    public static GameManager instance;


    void Awake()
    {
        // Makes sure a second instance of the game manager is not started
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject); // Keeps the game manager alive across scenes
    }

    void Start()
    {
        score = 0;
        timeLeft = timerDuration;
        isGameOver = false;
    }

    void Update()
    {
        if (isGameOver) return;
        // Decrease the timer
        timeLeft -= Time.deltaTime;

        // Update the timer display
        timerElem.text = $"Time: {Mathf.CeilToInt(timeLeft)}";

        // Check if the timer has run out
        if (timeLeft <= 0)
        {
            Debug.Log("Time's up!");
            GameOver();
        }
    }

    public void increaseScore()
    {
        score += 1;
        Debug.Log($"Eggs: {score}");
        eggsElem.text = $"Eggs: {score}";
        timeLeft = timerDuration;
    }
    
    private void GameOver()
    {
      isGameOver = true;
      // Find the player object using the "Player" tag
      GameObject player = GameObject.FindWithTag("Player");
      if (player != null)
      {
         Destroy(player); // Destroy the player object
         Debug.Log("Player destroyed!");
      }
      else
      {
         Debug.LogWarning("Player object not found!");
      }
   }
}  // Here you can add logic to handle the end of the game, like showing a game over screen


