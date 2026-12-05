using System.Collections;
using System;
using UnityEngine;

[RequireComponent(typeof(Collider2D),typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private EnemyShooter _shooter;
    [SerializeField] private EnemyAnimator _animator;

    private Collider2D _collider2D;

    private bool _isDead;

    private bool _pendingKilledByBullet;

    public event Action<Enemy, bool> Died;

    private void Awake()
    {
        _collider2D = GetComponent<Collider2D>();

        _collider2D.isTrigger = true;

        Rigidbody2D rigidbody2D = GetComponent<Rigidbody2D>();

        rigidbody2D.gravityScale = 0;

        rigidbody2D.freezeRotation = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_isDead)
        {
            return;
        }

        bool isBulletKill = collision.gameObject.TryGetComponent<Bullet>(out _);

        if (isBulletKill || collision.gameObject.TryGetComponent<InvisibleBorder>(out _)
            || collision.gameObject.TryGetComponent<Bird>(out _))
        {
            _isDead = true;

            _pendingKilledByBullet = isBulletKill;

            _collider2D.enabled = false;

            _animator.Die();
        }
    }

    public void OnDeathAnimationFinished()
    {
        StartCoroutine(WaitForAnimationEnd());
    }

    public void Initialize(BulletSpawner bulletSpawner)
    {
        _isDead = false;

        _pendingKilledByBullet = false;

        _collider2D.enabled = true;

        _shooter.Initialize(bulletSpawner);
    }

    private IEnumerator WaitForAnimationEnd()
    {
        yield return null;

        _animator.ResetState();

        Died?.Invoke(this, _pendingKilledByBullet);
    }
}