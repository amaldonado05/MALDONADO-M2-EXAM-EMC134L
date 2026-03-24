using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelTimer : MonoBehaviour
{
    [Header("Timer")]
    public float timeRemaining = 10f;
    public bool timerIsRunning = true;

    [Header("UI")]
    public TMP_Text timerText;
    public GameObject gameOverText;
    public GameObject restartText;

    private bool gameOver = false;

    void Start()
    {
        Time.timeScale = 1f;

        if (gameOverText != null)
            gameOverText.SetActive(false);

        if (restartText != null)
            restartText.SetActive(false);
    }

    void Update()
    {
        if (timerIsRunning)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;

                if (timeRemaining < 0)
                    timeRemaining = 0;

                UpdateTimerDisplay(timeRemaining);
            }
            else
            {
                timeRemaining = 0;
                timerIsRunning = false;
                TriggerGameOver();
            }
        }

        if (gameOver && Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    void UpdateTimerDisplay(float timeToDisplay)
    {
        if (timerText != null)
        {
            timerText.text = "Time: " + Mathf.CeilToInt(timeToDisplay).ToString();
        }
    }

    void TriggerGameOver()
    {
        gameOver = true;
        Time.timeScale = 0f;

        if (gameOverText != null)
            gameOverText.SetActive(true);

        if (restartText != null)
            restartText.SetActive(true);
    }
}