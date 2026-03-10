using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int score = 0;
    public int lives = 3;
    public int aliens = 28;
    public int level = 1;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI winText;
    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI nextLevelText;

    
    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        scoreText.text = "Score: " + score;
        livesText.text = "Lives: " + lives;
        levelText.text = "Level: " + level;
    }

    public void AddScore(int value)
    {
        score += value;
    }

    public void LoseLife()
    {
        lives--;

        if(lives <= 0)
        {
            Debug.Log("GAME OVER");
        }
    }

    public void WinGame()
    {
        winText.text = "YOU WIN!";
    }

    public void KillAllien()
    {
        aliens--;

        if(aliens <= 0)
        {
            if (level < 3)
            {
                level++;
                nextLevelText.text = "LEVEL " + level;
                NextLevel();
            }
            else
            {
                WinGame();
            }
        }
    }

    public void GameOver()
    {
        gameOverText.text = "GAME OVER";
        StopGame();
    }

    void StopGame()
    {
        Time.timeScale = 0;
    }

    public int getLevel()
    {
        return level;
    }

    public int getScore()
    {
        return score;
    }

    void NextLevel()
    {
        SceneManager.LoadScene("SampleScene");
        score = getScore();
        level = getLevel();
    }
    

}