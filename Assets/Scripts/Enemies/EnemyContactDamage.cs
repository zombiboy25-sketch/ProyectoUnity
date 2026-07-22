using UnityEngine;

/// <summary>
/// Aplica daño al jugador cuando el enemigo lo toca.
/// Se coloca en el GameObject "Enemy", junto al Collider2D principal (no trigger,
/// ya que el enemigo también debe colisionar físicamente con el suelo).
/// </summary>
public class EnemyContactDamage : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }
    }
}

