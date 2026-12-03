using UnityEngine;

public enum PlayerState { Idle, Run, Jump, Fall, WallSlide, Dash }

[RequireComponent(typeof(Rigidbody2D), typeof(InputReader))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] PlayerStats stats;
    [SerializeField] SpriteRenderer sprite;
    [SerializeField] bool spriteFacesLeft = true;

    [Header("Ground Check")]
    [SerializeField] Transform groundCheck;
    [SerializeField] Vector2 groundCheckSize = new(0.45f, 0.1f);
    [SerializeField] LayerMask groundLayer;

    public PlayerState State { get; private set; }
    public bool IsGrounded { get; private set; }
    public int Facing { get; private set; } = 1;
    public int WallDir {get; private set; }
    public Vector2 Velocity => rb.linearVelocity;
    BoxCollider2D col;
    float lockTimer;
    float dashTimer;
    float dashCooldownTimer;
    Vector2 dashDir;
    bool dashAvailable = true;

    Rigidbody2D rb;
    InputReader input;
    float baseGravity;
    float coyoteTimer; 
    float bufferTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        input = GetComponent<InputReader>();
        baseGravity = rb.gravityScale;
        col = GetComponent<BoxCollider2D>();
    }

    void OnEnable()
    {
        input.JumpPressed += OnJumpPressed;
        input.JumpReleased += OnJumpReleased;
        input.DashPressed += OnDashPressed;
    }

    void OnDisable()
    {
        input.JumpPressed -= OnJumpPressed;
        input.JumpReleased -= OnJumpReleased;
        input.DashPressed -= OnDashPressed;
    }

    void FixedUpdate()
    {
        CheckGround();
        checkWall();
        TickTimers();

        if (State == PlayerState.Dash)
            TickDash();
        else
        TickNormal();

        UpdateState();
    }

    void CheckGround() =>
        IsGrounded = Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundLayer);
    
    void checkWall()
    {
        Bounds b = col.bounds;
        const float depth = 0.08f;
        Vector2 size = new(depth, b.size.y * 0.7f);
        float offset = b.extents.x + depth * 0.5f;
        Vector2 right = new(b.center.x + offset, b.center.y);
        Vector2 left = new(b.center.x - offset, b.center.y);

        if (Physics2D.OverlapBox(right, size, 0f, groundLayer))
            WallDir = 1;
        else if (Physics2D.OverlapBox(left, size, 0f, groundLayer))
            WallDir = -1;
        else
            WallDir = 0;
    }
    
    bool PushingIntoWall => WallDir != 0 && input.Move.x * WallDir > 0.01f;

    void TickTimers()
    {
        coyoteTimer = IsGrounded ? stats.coyoteTime : coyoteTimer - Time.fixedDeltaTime;
        bufferTimer -= Time.fixedDeltaTime;
        lockTimer -= Time.fixedDeltaTime;

        dashCooldownTimer -= Time.fixedDeltaTime;

        if (IsGrounded && dashCooldownTimer <= 0f)
            dashAvailable = true;
    }

    void TickNormal()
    {
        Run();
        TryJump();
        ApplyGravity();
        WallSlide();
    }

    void Run()
    {
        if (lockTimer > 0f) 
            return;

        float x = input.Move.x;
        if (Mathf.Abs(x) > 0.01f)
        {
            Facing = x > 0f ? 1 : -1;
            applyFacing();
        }

        float target = x * stats.maxSpeed;
        float rate = Mathf.Abs(x) > 0.01f ? stats.acceleration : stats.deceleration;
        float vx = Mathf.MoveTowards(rb.linearVelocity.x, target, rate * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector2(vx, rb.linearVelocity.y);
    }

    void OnJumpPressed() => bufferTimer = stats.jumpBufferTime;

    void OnDashPressed()
    {
        if (State == PlayerState.Dash || dashCooldownTimer > 0 || !dashAvailable)
            return;
        
        Vector2 dir = input.Move;

        if (IsGrounded && dir.y <0f)
            dir.y = 0f;

        dashDir = dir.sqrMagnitude > 0.01f ? dir.normalized : new Vector2(Facing, 0f);

        dashTimer = stats.dashDuration;
        dashCooldownTimer = stats.dashCooldown;
        dashAvailable = false;
        State = PlayerState.Dash;
    }

    void TickDash()
    {
        rb.gravityScale = 0f;
        rb.linearVelocity = dashDir * stats.dashSpeed;
        dashTimer -= Time.fixedDeltaTime;

        if (dashTimer <= 0f)
        {
            rb.linearVelocity *= 0.4f;
            State = PlayerState.Fall;
        }
    }
    void OnJumpReleased()
    {
        if (State != PlayerState.Jump) return;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * stats.jumpCutMultiplier);
    }

    void TryJump()
    {
        if (bufferTimer <= 0f)
            return;
        if (coyoteTimer > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, stats.jumpVelocity);
        }
        else if (!IsGrounded && WallDir != 0)
        {
            rb.linearVelocity = new Vector2(-WallDir * stats.wallJumpVelocity.x, stats.wallJumpVelocity.y);
            Facing = -WallDir;

            if(sprite) sprite.flipX = Facing < 0;
            lockTimer = stats.wallJumpLockTime;
        }
        else
            return;

        bufferTimer = coyoteTimer = 0f;
    }

    void WallSlide()
    {
        if (IsGrounded || !PushingIntoWall || rb.linearVelocity.y >= 0f)
            return;
        
        float vy = Mathf.Max(rb.linearVelocity.y, -stats.wallSlideSpeed);
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, vy);
    }

    void ApplyGravity()
    {
        bool falling = rb.linearVelocity.y < 0f;
        rb.gravityScale = falling ? baseGravity * stats.fallGravityMultiplier : baseGravity;
        float vy = Mathf.Max(rb.linearVelocity.y, -stats.maxFallSpeed);
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, vy);
    }

    

    void applyFacing()
    {
        if (!sprite)
        return;
        sprite.flipX = spriteFacesLeft ? Facing > 0 : Facing < 0;
    }

    void UpdateState()
    {
        if (State == PlayerState.Dash)
            return;

        if (IsGrounded)
            State = Mathf.Abs(rb.linearVelocity.x) > 0.1f ? PlayerState.Run : PlayerState.Idle;
        else if (rb.linearVelocity.y > 0.1f)
            State = PlayerState.Jump;
        else if (PushingIntoWall)
            State = PlayerState.WallSlide;
        else
            State = PlayerState.Fall;
    }

    void OnDrawGizmosSelected()
    {
        if (!groundCheck) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
    }
}