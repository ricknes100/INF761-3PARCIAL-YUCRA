using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text livesText;
    [Header("Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    private void Start()
    {
        // Suscribirse a los eventos del GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged +=
            UpdateScore;
            GameManager.Instance.OnLivesChanged +=
            UpdateLives;
            // Inicializar con valores actuales
            UpdateScore(GameManager.Instance.Score);
            UpdateLives(GameManager.Instance.Lives);
        }
        // Asegurar que los paneles estén ocultos
        if (pausePanel != null)
            pausePanel.SetActive(false);
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }
    private void Update()
    {
        // Pausa con Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }
    private void UpdateScore(int score)
    {
        if (scoreText != null)
            scoreText.text = $"Llaves: {score}";
    }

    private void UpdateLives(int lives)
    {
        if (livesText != null)
            livesText.text = $"Vidas: {lives}";
    }

    // ── Pausa ──
    public void TogglePause()
    {
        if (pausePanel == null) return;
        bool isPaused = pausePanel.activeSelf;
        pausePanel.SetActive(!isPaused);
        Time.timeScale = isPaused ? 1f : 0f;
    }
    public void ResumeGame()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }
    // ── Game Over ──
    public void ShowGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }
    // ── Botones ──
    public void OnRestartButton()
    {
        Time.timeScale = 1f;
        GameManager.Instance.RestartGame();
    }
    public void OnMainMenuButton()
    {
        Time.timeScale = 1f;
        GameManager.Instance.LoadMainMenu();
    }
    public void OnQuitButton()
    {
        GameManager.Instance.QuitGame();
    }

    private void OnDestroy()
    {
        // Desuscribirse para evitar memory leaks
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged -=
            UpdateScore;
            GameManager.Instance.OnLivesChanged -=
            UpdateLives;
        }
    }

}
