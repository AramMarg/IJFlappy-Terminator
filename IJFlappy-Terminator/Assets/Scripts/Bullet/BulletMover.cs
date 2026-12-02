using UnityEngine;

public class BulletMover : MonoBehaviour
{
    private float _speed;
    private Vector2 _direction;
    private Rigidbody2D _rigidbody2D;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        _rigidbody2D.velocity = _direction * _speed;
    }

    public void SetDirection(Vector2 direction)
    {
        _direction = direction;
    }

    public void SetSpeed(float speed)
    {
        _speed = speed;
    }
}
