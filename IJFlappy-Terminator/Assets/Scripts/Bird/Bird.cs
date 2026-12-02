using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Bird : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private BirdMover _mover;
    [SerializeField] private BirdAnimator _animator;
    [SerializeField] private BirdShooter _birdShooter;

    private Rigidbody2D _rigidbody2D;
    private Collider2D _collider2D;

    private bool _isDead;

    private Vector3 _startPosition;

    public event Action Died;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _collider2D = GetComponent<Collider2D>();

        _collider2D.isTrigger = true;

        _startPosition = transform.position;
    }

    private void OnEnable()
    {
        _inputReader.JumpPressed += OnJumpPressed;
        _inputReader.ShootPressed += OnShootPressed;
    }

    private void OnDisable()
    {
        _inputReader.JumpPressed -= OnJumpPressed;
        _inputReader.ShootPressed -= OnShootPressed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_isDead)
            return;
        
        if (collision.gameObject.TryGetComponent<InvisibleBorder>(out _)
            || collision.gameObject.TryGetComponent<Enemy>(out _)
            || collision.gameObject.TryGetComponent<Bullet>(out _))
        {
            _isDead = true;

            _rigidbody2D.velocity = Vector2.zero;
            _rigidbody2D.bodyType = RigidbodyType2D.Kinematic;

            _collider2D.enabled = false;

            _animator.Die();
        }
    }

    public void OnDeathAnimationFinished()
    {
        Died?.Invoke();
    }

    public void ResetState()
    {
        _isDead = false;

        transform.position = _startPosition;
        transform.rotation = Quaternion.identity;

        _rigidbody2D.bodyType = RigidbodyType2D.Dynamic;
        _rigidbody2D.velocity = Vector2.zero;

        _collider2D.enabled = true;
    }

    private void OnJumpPressed()
    {
        _mover.Jump();
    }

    private void OnShootPressed()
    {
        _animator.Shoot();

        _birdShooter.Shoot();
    }
}