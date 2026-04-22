using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public Player player;

    public TMP_Text scoreText;
    public TMP_Text highScoreText; 

    public GameObject playButton;
    public GameObject gameOver;

    private int score;
    private int highScore; 

    private void Awake()
    {
        Application.targetFrameRate = 60;
        
        
        highScore = PlayerPrefs.GetInt("HighScore", 0); 
        highScoreText.text = "High Score: " + highScore.ToString(); 

        Pause();
    }

    public void Play()
    {
        score = 0;
        scoreText.text = score.ToString();

        playButton.SetActive(false);
        gameOver.SetActive(false);

        Time.timeScale = 1f;
        
        player.enabled = false;
        player.enabled = true;

        Pipes[] pipes = FindObjectsOfType<Pipes>();

        for (int i = 0; i < pipes.Length; i++)
        {
            pipes[i].gameObject.SetActive(false);
        }
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        player.enabled = false;
    }

    public void GameOver()
    {
        gameOver.SetActive(true);
        playButton.SetActive(true);

        Time.timeScale = 0f; 
    }

    public void IncreaseScore()
    {
        score++;
        scoreText.text = score.ToString();

        
        if (score > highScore)
        {
            highScore = score; 
            highScoreText.text = "High Score: " + highScore.ToString(); 
            PlayerPrefs.SetInt("HighScore", highScore); 
        }
    }

    
    private void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetHighScore();
            Debug.Log("Rekor başarıyla sıfırlandı!"); 
        }
    }

    
    public void ResetHighScore()
    {        
        PlayerPrefs.DeleteKey("HighScore");
        highScore = 0;
        highScoreText.text = "High Score: 0";
    }
}