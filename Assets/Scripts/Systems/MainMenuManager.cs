using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private TMP_Text highScoreText;
    private void Start()
    {
        // Mostrar high score guardado
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (highScoreText != null)
        {
            highScoreText.text =
            $"Record: {highScore}";
        }
        // Asegurar que el tiempo esté normal
        Time.timeScale = 1f;
    }
    public void OnPlayButton()
    {
        // Inicializar el juego si el
        // GameManager ya existe
        if (GameManager.Instance != null)
        {
            GameManager.Instance.InitializeGame();
        }
        SceneManager.LoadScene("GameScene");
    }

    public void OnQuitButton()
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
