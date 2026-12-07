using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerController), typeof(InputReader), typeof(LineRenderer))]
public class PlayerGrapple : MonoBehaviour
{
    [SerializeField] PlayerStats stats;
    [SerializeField] LayerMask anchorLayer;
    [SerializeField] LayerMask groundLayer;

    public event Action Attached;

    PlayerController player;
    InputReader input;
    Rigidbody2D rb;
    LineRenderer rope;
    DistanceJoint2D joint;
    Transform anchor;
    float cooldownTimer;

    void Awake()
    {
        player = GetComponent<PlayerController>();
        input = GetComponent<InputReader>();
        rb = GetComponent<Rigidbody2D>();
        rope = GetComponent<LineRenderer>();
        rope.positionCount = 2;
        rope.enabled = false;
    }

    void OnEnable()
    {
        input.GrapplePressed += Attach;
        input.GrappleReleased += OnGrappleReleased;
        input.JumpPressed += OnJumpPressed;
        input.DashPressed += OnDashPressed;
    }

    void OnDisable()
    {
        input.GrapplePressed -= Attach;
        input.GrappleReleased -= OnGrappleReleased;
        input.JumpPressed -= OnJumpPressed;
        input.DashPressed -= OnDashPressed;
    }

    void OnGrappleReleased() => Release(true);
    void OnJumpPressed() => Release(true);
    void OnDashPressed() => Release(false);
    public void ForceRelease() => Release(false);

    void Attach()
    {
        if (anchor != null || cooldownTimer > 0f || player.State == PlayerState.Dash) return;
        anchor = FindAnchor(GetAimDirection());
        if (anchor == null) return;

        joint = gameObject.AddComponent<DistanceJoint2D>();
        joint.autoConfigureConnectedAnchor = false;
        joint.connectedAnchor = anchor.position;
        joint.autoConfigureDistance = false;
        joint.distance = Vector2.Distance(rb.position, anchor.position);
        joint.maxDistanceOnly = true;

        player.SetGrappling(true);
        rope.enabled = true;
        Attached?.Invoke();
    }

    void Release(bool boost)
    {
        if (anchor == null) return;

        if (boost)
            rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity * stats.releaseBoost, stats.maxReleaseSpeed);

        if (joint != null) Destroy(joint);
        joint = null;
        anchor = null;
        rope.enabled = false;
        cooldownTimer = stats.grappleCooldown;
        player.SetGrappling(false);
    }

    void FixedUpdate()
    {
        cooldownTimer -= Time.fixedDeltaTime;
        if (joint == null) return;

        rb.AddForce(Vector2.right * (input.Move.x * stats.swingForce));

        float reel = input.Move.y * stats.reelSpeed * Time.fixedDeltaTime;
        joint.distance = Mathf.Clamp(joint.distance - reel, 1.5f, stats.grappleRange);
    }

    void LateUpdate()
    {
        if (anchor == null) return;
        rope.SetPosition(0, transform.position);
        rope.SetPosition(1, anchor.position);
    }

    Vector2 GetAimDirection()
    {
        var pad = Gamepad.current;
        if (pad != null && pad.leftStick.ReadValue().sqrMagnitude > 0.25f)
            return pad.leftStick.ReadValue().normalized;

        if (Mouse.current == null) return Vector2.up;
        Vector2 mouse = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        return (mouse - rb.position).normalized;
    }

    Transform FindAnchor(Vector2 aim)
    {
        Transform best = null;
        float bestDot = 0.5f;

        foreach (var hit in Physics2D.OverlapCircleAll(rb.position, stats.grappleRange, anchorLayer))
        {
            Vector2 to = (Vector2)hit.transform.position - rb.position;
            if (Physics2D.Linecast(rb.position, hit.transform.position, groundLayer)) continue;

            float dot = Vector2.Dot(aim, to.normalized);
            if (dot > bestDot) { bestDot = dot; best = hit.transform; }
        }
        return best;
    }

    void OnDrawGizmosSelected()
    {
        if (stats == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, stats.grappleRange);
    }
}