using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public TMP_Text scoreText;
    public TMP_Text highscoreText;

    public int score = 0;
    int highscore = 0;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        highscore = PlayerPrefs.GetInt("highscore", 0);
        scoreText.text = "SCORE: " + score.ToString();
        highscoreText.text = "HIGHSCORE: " + highscore.ToString();
    }

    public void AddScore(int points)
    {
        score += points;
        scoreText.text = "SCORE: " + score.ToString();
        if (score > highscore)
        {
            highscore = score;
            highscoreText.text = "HIGHSCORE: " + highscore.ToString();
            PlayerPrefs.SetInt("highscore", highscore);
        }
    }
}
