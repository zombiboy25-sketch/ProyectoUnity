using UnityEngine;

/// <summary>
/// Controla el movimiento horizontal, el salto y la detección de suelo del jugador.
/// Se coloca directamente en el GameObject "Player".
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float moveSpeed = 6f;      // Velocidad horizontal en unidades/seg
    [SerializeField] private float jumpForce = 12f;      // Fuerza aplicada al saltar

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;      // Referencia al hijo "GroundCheck"
    [SerializeField] private float groundCheckRadius = 0.15f;
    [SerializeField] private LayerMask groundLayer;      // Se asigna en el Inspector: Layer "Ground"

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    private float horizontalInput;
    private bool isGrounded;
    private bool facingRight = true;

    // Referencia pública de solo lectura para que otros scripts (Shooting, Animator)
    // sepan hacia dónde mira el personaje sin duplicar lógica.
    public bool FacingRight => facingRight;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>(); // puede ser null si aún no agregaste el Animator (Capítulo 5)
    }

    private void Update()
    {
        // Leemos el input una vez por frame en Update (input siempre se lee aquí, nunca en FixedUpdate)
        horizontalInput = Input.GetAxisRaw("Horizontal"); // -1, 0 o 1

        // Ground check: círculo invisible en los pies que detecta el Layer "Ground"
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            Jump();
        }

        HandleFlip();
        UpdateAnimatorParameters();
    }

    private void FixedUpdate()
    {
        // El movimiento físico siempre se aplica en FixedUpdate, no en Update,
        // para que sea consistente sin importar el framerate.
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
        // Nota: en versiones de Unity anteriores a 6 el campo se llama "velocity" en vez de "linearVelocity".
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    private void HandleFlip()
    {
        // Voltea el sprite según la dirección de movimiento (Sprite Flip)
        if (horizontalInput > 0 && !facingRight)
        {
            Flip();
        }
        else if (horizontalInput < 0 && facingRight)
        {
            Flip();
        }
    }

    private void Flip()
    {
        facingRight = !facingRight;
        spriteRenderer.flipX = !facingRight;
    }

    private void UpdateAnimatorParameters()
    {
        if (animator == null) return;
        animator.SetFloat("Speed", Mathf.Abs(horizontalInput));
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetFloat("VerticalVelocity", rb.linearVelocity.y);
    }

    // Dibuja el radio del ground check en la vista de Scene, solo con fines de depuración.
    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}

