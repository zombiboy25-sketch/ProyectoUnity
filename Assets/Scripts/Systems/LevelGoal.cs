using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Detecta cuando el jugador llega a la meta del nivel: bloquea su movimiento
/// y carga la escena de Victoria.
/// Se coloca en el GameObject "Goal".
/// </summary>
public class LevelGoal : MonoBehaviour
{
    [SerializeField] private float delayBeforeLoad = 1f; // da tiempo a una pequeña animación/celebración

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerMovement movement = other.GetComponent<PlayerMovement>();
        if (movement != null) movement.enabled = false;

        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        Invoke(nameof(LoadVictoryScene), delayBeforeLoad);
    }

    private void LoadVictoryScene()
    {
        SceneManager.LoadScene("Victory");
    }
}

