using System;
using UnityEngine;

[RequireComponent(typeof(Collider2D), typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private BulletMover _bulletMover;

    public event Action<Bullet> Collided;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;

        GetComponent<Rigidbody2D>().gravityScale = 0;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Collided?.Invoke(this);
    }

    public void SetDirection(Vector2 direction)
    {
        _bulletMover.SetDirection(direction);
    }

    public void SetSpeed(float speed)
    {
        _bulletMover.SetSpeed(speed);
    }

    public void ResetState()
    {
        transform.rotation = Quaternion.identity;

        _bulletMover.SetDirection(Vector2.zero);
    }
}