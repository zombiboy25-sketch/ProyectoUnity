using UnityEngine;

/// <summary>
/// Comportamiento del proyectil: viaja en línea recta, hace daño a enemigos
/// al impactar, y se autodestruye tras un tiempo o al colisionar.
/// Se coloca en el Prefab "Projectile".
/// </summary>
public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 12f;
    [SerializeField] private float lifeTime = 3f;   // Segundos antes de autodestruirse si no golpea nada
    [SerializeField] private int damage = 1;

    private Vector2 direction = Vector2.right;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        // Autodestrucción por tiempo, evita que queden proyectiles "perdidos"
        // volando fuera de cámara para siempre, lo cual consumiría memoria.
        Destroy(gameObject, lifeTime);
    }

    // Llamado justo después de Instantiate() desde PlayerShooting.
    // Define hacia dónde debe volar el proyectil.
    public void SetDirection(Vector2 newDirection)
    {
        direction = newDirection.normalized;

        // Si el proyectil viaja hacia la izquierda, volteamos su sprite.
        if (direction.x < 0)
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = direction * speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Impacto contra un enemigo
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }
            Destroy(gameObject);
            return;
        }

        // Impacto contra el suelo/pared: el proyectil también se destruye.
        if (other.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}

