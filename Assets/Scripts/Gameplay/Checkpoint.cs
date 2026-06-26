using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private SpriteRenderer flagSprite;
    [SerializeField]
    private Color activatedColor
    = Color.green;
    private bool isActivated;
    private Color originalColor;
    private void Start()
    {
        if (flagSprite != null)
            originalColor = flagSprite.color;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isActivated) return;
        if (!collision.CompareTag("Player")) return;
        isActivated = true;
        // Actualizar el respawn en la KillZone
        KillZone killZone =
        FindFirstObjectByType<KillZone>();
        if (killZone != null)
        {
            killZone.SetRespawnPoint(
            transform.position
            );
        }
        // Feedback visual
        if (flagSprite != null)
        {
            flagSprite.color = activatedColor;
        }
        Debug.Log($"Checkpoint activado en " +
        $"{transform.position}");
    }
}
