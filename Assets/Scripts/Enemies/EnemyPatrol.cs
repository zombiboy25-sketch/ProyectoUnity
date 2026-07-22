using UnityEngine;

/// <summary>
/// Hace que el enemigo camine de un lado a otro entre dos puntos fijos.
/// Se coloca en el GameObject "Enemy".
/// </summary>
public class EnemyPatrol : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float speed = 2f;

    private Transform currentTarget;
    private SpriteRenderer spriteRenderer;
    private Animator animator; // opcional, si el enemigo tiene animaciones

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        currentTarget = pointB;
    }

    private void Update()
    {
        MoveTowardsTarget();

        if (animator != null)
        {
            animator.SetFloat("Speed", speed);
        }
    }

    private void MoveTowardsTarget()
    {
        transform.position = Vector3.MoveTowards(transform.position, currentTarget.position, speed * Time.deltaTime);

        // Voltea el sprite según la dirección de movimiento
        spriteRenderer.flipX = currentTarget.position.x < transform.position.x;

        // Al llegar al punto objetivo, cambia hacia el otro extremo
        if (Vector3.Distance(transform.position, currentTarget.position) < 0.05f)
        {
            currentTarget = currentTarget == pointA ? pointB : pointA;
        }
    }
}

