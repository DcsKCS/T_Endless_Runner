using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Animation")]
    [Tooltip("Animator used to control the player's animations.")]
    [SerializeField] private Animator animator;

    private PlayerStats playerStats;

    [Header("Ground Check")]
    [Tooltip("Transform used as the ground detection point.")]
    [SerializeField] private Transform groundCheck;

    [Tooltip("Radius used to detect whether the player is grounded.")]
    [SerializeField, Min(0f)]
    private float groundCheckRadius = 0.2f;

    [Tooltip("Layers considered as ground.")]
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private int jumpCount;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        playerStats = GameManager.Instance.GetPlayerStats();
    }

    private void OnEnable()
    {
        GameManager.Instance.InputActions.Player.Jump.performed += OnJump;
    }

    private void OnDisable()
    {
        GameManager.Instance.InputActions.Player.Jump.performed -= OnJump;
    }

    private void Update()
    {
        CheckGround();
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        TryJump();
    }

    private void CheckGround()
    {
        bool wasGrounded = isGrounded;

        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        if (isGrounded && !wasGrounded)
        {
            animator.SetBool("Landed", true);
            jumpCount = playerStats.maxJumpCount;
        }
    }

    private void TryJump()
    {
        if (jumpCount <= 0)
            return;

        GameManager.Instance.PlaySFX(playerStats.jumpSound);

        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            playerStats.jumpForce
        );

        animator.SetBool("Landed", false);
        animator.SetTrigger("Jump");

        jumpCount--;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
            return;

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            groundCheck.position,
            groundCheckRadius
        );
    }

    /*=======================================Collision Management=======================================*/

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            GameManager.Instance.OnGameOver();
        }
    }
}