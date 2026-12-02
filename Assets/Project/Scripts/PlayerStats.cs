using UnityEngine;

[CreateAssetMenu(menuName = "GrappleDash/Player Stats")]
public class PlayerStats : ScriptableObject
{
    [Header("Run")]
    public float maxSpeed = 9f;
    public float acceleration = 90f;
    public float deceleration = 70f;

    [Header("Jump")]
    public float jumpVelocity = 16f;
    [Range(0f, 1f)] public float jumpCutMultiplier = 0.4f;
    public float fallGravityMultiplier = 1.6f;
    public float maxFallSpeed = 22f;

    [Header("Forgiveness (Day 8)")]
    public float coyoteTime = 0.1f;
    public float jumpBufferTime = 0.12f;

    [Header("Wall (Days 10-11)")]
    public float wallSlideSpeed = 2.5f;
    public Vector2 wallJumpVelocity = new(9f, 15f);
    public float wallJumpLockTime = 0.18f;

    [Header("Dash (Day 12)")]
    public float dashSpeed = 24f;
    public float dashDuration = 0.16f;
    public float dashCooldown = 0.5f;

    [Header("Grapple (Days 15-17)")]
    public float grappleRange = 12f;
    public float swingForce = 35f;
    public float reelSpeed = 6f;
    public float releaseBoost = 1.25f;
    public float maxReleaseSpeed = 26f;
    public float grappleCooldown = 0.25f;
}