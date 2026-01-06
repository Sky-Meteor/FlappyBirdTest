using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUIManager : MonoBehaviour
{
    public static GameOverUIManager Instance;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    public TextMeshProUGUI gameOverText;
    public TMP_ColorGradient goldGradient;
    public TMP_ColorGradient defaultGradient;
    public static int Score;

    private int highScore;
    
    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
        
        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    void Start()
    {
        if (UIManager.Instance.firstLaunch)
        {
            gameOverText.gameObject.SetActive(false);
            gameObject.SetActive(false);
            UIManager.Instance.firstLaunch = false;
            UIManager.Instance.ShowMainMenu();
        }
    }

    public void ShowFailUI()
    {
        gameOverText.gameObject.SetActive(true);
        gameObject.SetActive(true);
        StartCoroutine(ShowScore(Score));
        Time.timeScale = 0;
    }
    
    public void RestartGame()
    {
        Score = 0;
        gameObject.SetActive(false);
        gameOverText.gameObject.SetActive(false);
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private int displayScore = 0;
    private IEnumerator ShowScore(int score)
    {
        displayScore = 0;
        scoreText.text = "Score: 0";
        highScoreText.text = "HighScore: " + highScore;
        highScoreText.colorGradientPreset = defaultGradient;
        
        yield return new WaitForSecondsRealtime(1f);
        while (displayScore < score)
        {
            displayScore++;
            scoreText.text = "Score: " + displayScore;
            yield return new WaitForSecondsRealtime(0.05f);
        }
        
        if (score > highScore)
        {
            PlayerPrefs.SetInt("HighScore", score);
            PlayerPrefs.Save();
            highScore = score;
            highScoreText.colorGradientPreset = goldGradient;
        }
        else
            highScoreText.colorGradientPreset = defaultGradient;

        highScoreText.text = "HighScore: " + highScore;
    }
}
