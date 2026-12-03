using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public enum GameState
{
    Ready,
    Playing,
    Paused,
    GameOver
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text countdownText;
    [SerializeField] private TMP_Text finalScoreText;

    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Game Objects")]
    [SerializeField] private SipaController sipa;

    private int score = 0;
    private string saveMessage = "";
    private GameState stateBeforePause;

    public GameState State { get; private set; }

    public bool IsPlaying
    {
        get
        {
            return State == GameState.Playing;
        }
    }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Time.timeScale = 1f;

        score = 0;

        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);

        UpdateScoreUI();

        StartCoroutine(StartRound());
    }

    private IEnumerator StartRound()
    {
        State = GameState.Ready;

        // Freeze the Sipa during countdown
        sipa.SetFrozen(true);

        countdownText.gameObject.SetActive(true);

        countdownText.text = "3";
        yield return new WaitForSeconds(1f);

        countdownText.text = "2";
        yield return new WaitForSeconds(1f);

        countdownText.text = "1";
        yield return new WaitForSeconds(1f);

        countdownText.text = "GO!";
        yield return new WaitForSeconds(0.7f);

        countdownText.gameObject.SetActive(false);

        State = GameState.Playing;

        // Release the Sipa
        sipa.SetFrozen(false);
    }

    public void AddScore(int amount)
    {
        if (!IsPlaying || amount <= 0)
            return;

        score += amount;

        // Save each new best, including when the app is interrupted mid-round.
        if (!PlayerProfile.Store.RecordScore(score, out saveMessage))
            Debug.LogWarning(saveMessage);

        UpdateScoreUI();

        Debug.Log("Score: " + score);
    }

    private void UpdateScoreUI()
    {
        scoreText.text = "Score: " + score + "   |   Best: " + PlayerProfile.Store.BestScore;
    }

    public void TogglePause()
    {
        if (State == GameState.Playing || State == GameState.Ready)
        {
            stateBeforePause = State;
            State = GameState.Paused;
            var player = FindAnyObjectByType<PlayerController>();
            if (player != null) player.StopMove();

            pausePanel.SetActive(true);

            Time.timeScale = 0f;
        }
        else if (State == GameState.Paused)
        {
            Time.timeScale = 1f;

            pausePanel.SetActive(false);

            State = stateBeforePause;
        }
    }

    public void GameOver()
    {
        if (State == GameState.GameOver)
            return;

        // A terminal state must cancel the pending countdown, including Ready-state failures.
        StopAllCoroutines();
        countdownText.gameObject.SetActive(false);
        pausePanel.SetActive(false);

        Time.timeScale = 1f;

        State = GameState.GameOver;

        sipa.SetFrozen(true);

        finalScoreText.text = "Final Score: " + score + "\n" +
            (PlayerProfile.Store.HasProfile ? "Best: " + PlayerProfile.Store.BestScore : "Guest round - score not saved") +
            (string.IsNullOrEmpty(saveMessage) ? "" : "\n" + saveMessage);

        gameOverPanel.SetActive(true);

        Debug.Log("GAME OVER");
    }

    private void OnApplicationFocus(bool focused)
    {
        if (!focused) PauseForInterruption();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) PauseForInterruption();
    }

    public void PauseForInterruption()
    {
        if (State == GameState.Playing || State == GameState.Ready) TogglePause();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("StartScene");
    }
}
