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
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out Collider2D collider))
        {
            Collided?.Invoke(this);
        }
    }

    public void Initialize(Transform position, Vector2 direction)
    {
        transform.position = position.position;

        _bulletMover.SetDirection(direction);
    }

    //public void SetOwner(BulletOwner bulletOwner)
    //{
    //    Owner = bulletOwner;
    //}
}
