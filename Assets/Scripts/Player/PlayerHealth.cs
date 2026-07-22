using UnityEngine;

/// <summary>
/// Gestiona el daño, la invulnerabilidad temporal y la muerte del jugador.
/// Se coloca en el GameObject "Player".
/// </summary>
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float invulnerabilityDuration = 1.5f;
    [SerializeField] private float blinkInterval = 0.1f; // parpadeo visual durante invulnerabilidad

    private bool isInvulnerable;
    private bool isDead;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private PlayerMovement playerMovement;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerMovement = GetComponent<PlayerMovement>();
    }

    public void TakeDamage(int amount)
    {
        if (isInvulnerable || isDead) return;

        GameManager.Instance.LoseLife();

        if (animator != null)
        {
            animator.SetTrigger("Hurt");
        }

        if (GameManager.Instance.CurrentLives <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(InvulnerabilityRoutine());
        }
    }

    private System.Collections.IEnumerator InvulnerabilityRoutine()
    {
        isInvulnerable = true;
        float elapsed = 0f;

        // Parpadeo visual simple alternando la visibilidad del sprite,
        // para darle feedback claro al jugador de que está a salvo temporalmente.
        while (elapsed < invulnerabilityDuration)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        spriteRenderer.enabled = true;
        isInvulnerable = false;
    }

    private void Die()
    {
        isDead = true;
        if (playerMovement != null) playerMovement.enabled = false;

        if (animator != null)
        {
            animator.SetBool("IsDead", true);
        }

        // GameManager.LoseLife() ya se encarga de cargar la escena GameOver
        // cuando las vidas llegan a 0, así que aquí solo bloqueamos el control.
    }

    // Detecta la KillZone (Capítulo 4.6): caer fuera del nivel cuenta como golpe letal directo.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("KillZone"))
        {
            // Fuerza la pérdida de todas las vidas restantes por caída al vacío.
            while (GameManager.Instance.CurrentLives > 0)
            {
                GameManager.Instance.LoseLife();
            }
        }
    }
}

