using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [Header("Game Settings")]
    [SerializeField] private int maxLives = 3;
    // Estado del juego
    private int currentScore;
    private int currentLives;
    private int highScore;
    // Propiedades públicas de solo lectura
    public int Score => currentScore;
    public int Lives => currentLives;
    public int HighScore => highScore;
    public int MaxLives => maxLives;
    // Eventos para notificar a la UI
    public System.Action<int> OnScoreChanged;
    public System.Action<int> OnLivesChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        // Cargar high score guardado
        highScore = PlayerPrefs.GetInt(
        "HighScore", 0
        );
        InitializeGame();
    }

    public void InitializeGame()
    {
        currentLives = maxLives;
        currentScore = 0;
        OnScoreChanged?.Invoke(currentScore);
        OnLivesChanged?.Invoke(currentLives);
    }

    public void AddScore(int points)
    {
        currentScore += points;
        OnScoreChanged?.Invoke(currentScore);
        // Actualizar high score
        if (currentScore > highScore)
        {
            highScore = currentScore;
            PlayerPrefs.SetInt(
            "HighScore", highScore
            );
            PlayerPrefs.Save();
        }
    }
    public void TakeDamage()
    {
        currentLives--;
        OnLivesChanged?.Invoke(currentLives);
        if (currentLives <= 0)
        {
            GameOver();
        }
    }

    public void AddLife()
    {
        if (currentLives < maxLives)
        {
            currentLives++;
            OnLivesChanged?.Invoke(currentLives);
        }
    }
    private void GameOver()
    {
        // Cargar pantalla de Game Over
        // (implementada como panel en la UI)
        UIManager uiManager =
        FindFirstObjectByType<UIManager>();
        if (uiManager != null)
        {
            uiManager.ShowGameOver();
        }
    }

    public void RestartGame()
    {
        InitializeGame();
        SceneManager.LoadScene("GameScene");
    }

    public void LoadNextLevel()
    {
        int currentIndex =
        SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            // Último nivel completado: volver al menú
            LoadMainMenu();
        }
    }

    public void LoadMainMenu()
    {
        InitializeGame();
        SceneManager.LoadScene("MainMenu");
    }
    public void QuitGame()
    {
        PlayerPrefs.Save();
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying
                = false;
        #else
        Application.Quit();
        #endif
    }
}
