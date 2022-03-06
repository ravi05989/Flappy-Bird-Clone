using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public bool gameOver;
    public GameObject gameOverObject;
    public GameObject scoreObject;
    public PlayerController player;
    public float scrollSpeed = -1.5f;
    public TMP_Text scoreText;
    public TMP_Text highScoreText;
    public TMP_Text scoreTextGo;
    public TMP_Text highScoreTextGo;

    public static GameManager instance;
    private int score = 0;
    private int highScore;

    // Start is called before the first frame update
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        } else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        highScore = PlayerPrefs.GetInt("highscore", 0);
        
    }

    // Update is called once per frame
    void Update()
    {      
        if (gameOver && player.canFlap)
        {
            int scene = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(scene);
        }
        SetHighScore();
    }
    public void PlayerDied()
    {
        gameOver = true;
        gameOverObject.SetActive(true);
        scoreObject.SetActive(false);      

        PlayerPrefs.SetInt("highscore", highScore);
        PlayerPrefs.Save();
    }

    public void PlayerScored()
    {
        if (!gameOver)
        {
            score++;            
            scoreText.text = ("Score: " + score).ToString();
            scoreTextGo.text = ("Score: " + score).ToString();
        }         
    }

    public void SetHighScore()
    {
        highScoreText.text = ("Highscore: " + highScore).ToString();
        highScoreTextGo.text = ("Highscore: " + highScore).ToString();

        if (score > highScore)
        {
            highScore = score;            
        }
    }
}
