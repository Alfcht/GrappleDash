using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;

public class PlayerFeedback : MonoBehaviour
{
    [Header("References")]
    [SerializeField] PlayerController player;
    [SerializeField] PlayerGrapple grapple;
    [SerializeField] Transform visual;
    [SerializeField] CinemachineImpulseSource impulse;
    [SerializeField] AudioSource sfx;
    [SerializeField] ParticleSystem dust;
    [SerializeField] TrailRenderer dashTrail;

    [Header("Clips")]
    [SerializeField] AudioClip jumpClip;
    [SerializeField] AudioClip landClip;
    [SerializeField] AudioClip dashClip;
    [SerializeField] AudioClip grappleClip;

    void Awake()
    {
        if (dashTrail) dashTrail.emitting = false;
    }

    void OnEnable()
    {
        player.Jumped += OnJumped;
        player.WallJumped += OnJumped;
        player.Landed += OnLanded;
        player.Dashed += OnDashed;
        grapple.Attached += OnAttached;
    }

    void OnDisable()
    {
        player.Jumped -= OnJumped;
        player.WallJumped -= OnJumped;
        player.Landed -= OnLanded;
        player.Dashed -= OnDashed;
        grapple.Attached -= OnAttached;
    }

    void OnJumped()
    {
        Play(jumpClip);
        Squash(new Vector3(-0.2f, 0.3f, 0f));
        if (dust) dust.Play();
    }

    void OnLanded()
    {
        Play(landClip);
        Squash(new Vector3(0.3f, -0.3f, 0f));
        if (dust) dust.Play();
        if (impulse) impulse.GenerateImpulse(0.15f);
    }

    void OnDashed()
    {
        Play(dashClip);
        if (impulse) impulse.GenerateImpulse(0.5f);
        if (dashTrail)
        {
            dashTrail.emitting = true;
            Invoke(nameof(StopTrail), 0.2f);
        }
    }

    void OnAttached()
    {
        Play(grappleClip);
        Squash(new Vector3(0.15f, 0.15f, 0f));
    }

    void StopTrail() => dashTrail.emitting = false;

    void Play(AudioClip clip)
    {
        if (clip != null && sfx != null) sfx.PlayOneShot(clip);
    }

    void Squash(Vector3 punch)
    {
        visual.DOComplete();                          // finish any running squash first
        visual.DOPunchScale(punch, 0.2f, 8, 0.5f);    // punch, duration, vibrato, elasticity
    }
}