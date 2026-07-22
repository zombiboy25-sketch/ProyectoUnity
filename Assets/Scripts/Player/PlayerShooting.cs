using UnityEngine;

/// <summary>
/// Permite al jugador disparar proyectiles en la dirección hacia la que mira.
/// Se coloca en el GameObject "Player", junto a PlayerMovement.
/// </summary>
public class PlayerShooting : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;      // Hijo vacío posicionado a la altura del arma/mano
    [SerializeField] private float fireRate = 0.35f;    // Segundos mínimos entre disparos

    private PlayerMovement playerMovement;
    private Animator animator;
    private float nextFireTime;

    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (Input.GetButtonDown("Fire1") && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    private void Shoot()
    {
        Vector2 direction = playerMovement.FacingRight ? Vector2.right : Vector2.left;

        GameObject projectileInstance = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        projectileInstance.GetComponent<Projectile>().SetDirection(direction);

        if (animator != null)
        {
            animator.SetTrigger("Shoot");
        }
    }
}

