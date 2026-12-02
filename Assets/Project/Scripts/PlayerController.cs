using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(InputReader))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] PlayerStats stats;

    [Header("Ground Check")]
    [SerializeField] Transform groundCheck;
    [SerializeField] Vector2 groundCheckSize = new(0.45f, 0.1f);
    [SerializeField] LayerMask groundLayer;

    Rigidbody2D rb;
    InputReader input;
    float baseGravity;
    bool isGrounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        input = GetComponent<InputReader>();
        baseGravity = rb.gravityScale;
    }

    void OnEnable()
    {
        input.JumpPressed += Jump;
        input.JumpReleased += CutJump;
    }

    void OnDisable()
    {
        input.JumpPressed -= Jump;
        input.JumpReleased -= CutJump;
    }

    void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundLayer);
        Run();
        ApplyGravity();
    }

    void Run()
    {
        float x = input.Move.x;
        float target = x * stats.maxSpeed;
        float rate = Mathf.Abs(x) > 0.01f ? stats.acceleration : stats.deceleration;
        float vx = Mathf.MoveTowards(rb.linearVelocity.x, target, rate * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector2(vx, rb.linearVelocity.y);
    }

    void Jump()
    {
        if (!isGrounded) return;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, stats.jumpVelocity);
    }

    void CutJump()
    {
        if (rb.linearVelocity.y > 0f)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * stats.jumpCutMultiplier);
    }

    void ApplyGravity()
    {
        bool falling = rb.linearVelocity.y < 0f;
        rb.gravityScale = falling ? baseGravity * stats.fallGravityMultiplier : baseGravity;
        float vy = Mathf.Max(rb.linearVelocity.y, -stats.maxFallSpeed);
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, vy);
    }

    void OnDrawGizmosSelected()
    {
        if (!groundCheck) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
    }
}