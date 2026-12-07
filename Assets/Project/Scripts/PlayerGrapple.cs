using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerController), typeof(InputReader), typeof(LineRenderer))]
public class PlayerGrapple : MonoBehaviour
{
    [SerializeField] PlayerStats stats;
    [SerializeField] LayerMask anchorLayer;
    [SerializeField] LayerMask groundLayer;
    PlayerController player; 
    DistanceJoint2D joint;
    public event System.Action Attached;

    InputReader input;
    Rigidbody2D rb;
    LineRenderer rope;
    Transform anchor;

    void Awake()
    {
        input = GetComponent<InputReader>();
        rb = GetComponent<Rigidbody2D>();
        rope = GetComponent<LineRenderer>();
        rope.positionCount = 2;
        rope.enabled = false;

        player = GetComponent<PlayerController>();
    }

    void OnEnable()
    {
        input.GrapplePressed += Attach;
        input.GrappleReleased += Detach;
    }

    void OnDisable()
    {
        input.GrapplePressed -= Attach;
        input.GrappleReleased -= Detach;
    }

    void Attach()
    {
        if (anchor != null || player.State == PlayerState.Dash)
        return;
        anchor = FindAnchor(GetAimDirection());

        if (anchor == null)
        return;

        joint = gameObject.AddComponent<DistanceJoint2D>();
        joint.autoConfigureConnectedAnchor = false;
        joint.connectedAnchor = anchor.position;
        joint.autoConfigureDistance = false;
        joint.distance = Vector2.Distance(rb.position, anchor.position);
        joint.maxDistanceOnly = true;

        player.SetGrappling(true);
        rope.enabled = true;
    }

    void Detach()
    {
        if (joint == null)
        return;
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
        float bestDot = 0.5f;   // anchor must be within about 60 degrees of the aim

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