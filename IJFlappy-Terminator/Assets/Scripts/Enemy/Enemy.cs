using System;
using UnityEngine;

[RequireComponent(typeof(Collider2D),typeof(Rigidbody2D))]

public class Enemy : MonoBehaviour
{
    //[SerializeField] private Animator _animator;

    public event Action<Enemy> Died;

    private void Awake()
    {
        Rigidbody2D rigidbody2D = GetComponent<Rigidbody2D>();

        rigidbody2D.gravityScale = 0;

        rigidbody2D.freezeRotation = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<InvissibleBorder>(out _)
            || collision.gameObject.TryGetComponent<Bird>(out _))
        {
            Died?.Invoke(this);

            //_animator.SetTrigger("Die");
        }

    }
}