using UnityEngine;

/// <summary>
/// Controla los puntos de vida del enemigo y su muerte al recibir daño
/// (por ejemplo, de un Projectile del jugador).
/// Se coloca en el GameObject "Enemy".
/// </summary>
public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 2;
    private int currentHealth;
    private Animator animator;

    private void Awake()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        // Deshabilita el movimiento y la colisión antes de destruir,
        // así ya no puede seguir dañando al jugador durante la animación de muerte.
        GetComponent<Collider2D>().enabled = false;
        EnemyPatrol patrol = GetComponent<EnemyPatrol>();
        if (patrol != null) patrol.enabled = false;

        if (animator != null)
        {
            animator.SetTrigger("Death");
            Destroy(gameObject, 0.8f); // da tiempo a que se vea la animación de muerte
        }
        else
        {
            Destroy(gameObject);
        }
    }
}

