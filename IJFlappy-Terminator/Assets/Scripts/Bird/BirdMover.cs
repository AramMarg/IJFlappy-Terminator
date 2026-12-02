using UnityEngine;

public class BirdMover : MonoBehaviour
{
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _jumpSpeed;
    [SerializeField] private float _rotationSpeed;
    [SerializeField] private float _minRotationZ;
    [SerializeField] private float _maxRotationZ;
    [SerializeField] private float _maxCeilingY = 9.5f;

    private Rigidbody2D _rigidbody2D;

    private Quaternion _minRotation;
    private Quaternion _maxRotation;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();

        _rigidbody2D.freezeRotation = true;

        _maxRotation = Quaternion.Euler(0, 0, _maxRotationZ);
        _minRotation = Quaternion.Euler(0, 0, _minRotationZ);
    }

    private void Update()
    {
        transform.rotation = Quaternion.RotateTowards(transform.rotation, _minRotation,
            _rotationSpeed * Time.deltaTime);
    }

    private void LateUpdate()
    {
        Vector3 currentPosition = transform.position;

        if (currentPosition.y > _maxCeilingY)
        {
            currentPosition.y = _maxCeilingY;

            transform.position = currentPosition;

            _rigidbody2D.velocity = new Vector2(_rigidbody2D.velocity.x, 0f);
        }
    }

    public void Jump()
    {
        _rigidbody2D.velocity = new Vector2(_moveSpeed, _jumpSpeed);

        transform.rotation = _maxRotation;
    }
}
