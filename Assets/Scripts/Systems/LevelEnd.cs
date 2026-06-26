using UnityEngine;

public class LevelEnd : MonoBehaviour
{
    [SerializeField] private GameObject victoryPanel;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (victoryPanel != null)
            {
                victoryPanel.SetActive(true);
                Time.timeScale = 0f; // pausa el juego
            }
        }
    }
}
