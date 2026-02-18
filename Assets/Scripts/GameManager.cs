using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int score;
    public int bestScore;

    [SerializeField]
    private TMPro.TextMeshProUGUI scoreText;

    [SerializeField]
    private TMPro.TextMeshProUGUI bestScoreText;

    [SerializeField]
    private TMPro.TextMeshProUGUI scoreGameOverText;

    [SerializeField]
    private TMPro.TextMeshProUGUI bestScoreGameOverText;

    private bool isPaused = false;
    private bool canPause = true;
    private GameObject pauseUI;
    private GameObject gameOverUI;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        Time.timeScale = 1;

        pauseUI = GameObject.Find("PauseUI");
        pauseUI.SetActive(false);
        gameOverUI = GameObject.Find("GameOverUI");
        gameOverUI.SetActive(false);

        score = 0;
        bestScore = PlayerPrefs.GetInt("BestScore", 0);
        scoreText.text = score.ToString();
        bestScoreText.text = bestScore.ToString(); 
    }

    // Update is called once per frame
    void Update()
    {
        if (canPause && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        if (!isPaused && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            isPaused = true;
            pauseUI.SetActive(true);
            Time.timeScale = 0;
        }
        else
        {
            isPaused = false;
            pauseUI.SetActive(false);
            Time.timeScale = 1;
        }
    }

    public void UpdateScore(int points)
    {
        score += points;
        scoreText.text = score.ToString();
        if (score > bestScore)
        {
            bestScore = score;
            bestScoreText.text = bestScore.ToString();
            PlayerPrefs.SetInt("BestScore", bestScore);
        }
    }

    public void GameOver()
    {
        Time.timeScale = 0;
        canPause = false;
        scoreGameOverText.text = "Your Score: " + score.ToString();
        bestScoreGameOverText.text = "Best Score: " + bestScore.ToString();
        gameOverUI.SetActive(true);
    }
}
