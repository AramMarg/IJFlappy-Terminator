using System.Collections;
using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [SerializeField] private float _shootSpeed = 10f;
    [SerializeField] private float _shootInterval = 2f;
    [SerializeField] private EnemyAnimator _enemyAnimator;

    private BulletSpawner _bulletSpawner;

    private WaitForSeconds _wait;
    private Coroutine _shootCoroutine;

    private void Awake()
    {
        _wait = new(_shootInterval);
    }

    private void OnEnable()
    {
        _shootCoroutine = StartCoroutine(ShootLoop());
    }

    private void OnDisable()
    {
        if (_shootCoroutine != null)
        {
            StopCoroutine(_shootCoroutine);
            _shootCoroutine = null;
        }
    }

    public void Initialize(BulletSpawner bulletSpawner)
    {
        _bulletSpawner = bulletSpawner;
    }

    private IEnumerator ShootLoop()
    {
        _wait ??= new(_shootInterval);

        while (true)
        {
            yield return _wait;
            Shoot();

            _enemyAnimator.Shoot();
        }
    }

    private void Shoot()
    {
        Bullet bullet = _bulletSpawner.Spawn(transform);

        bullet.gameObject.layer = LayersData.EnemyLayer;

        bullet.SetDirection(-transform.right);
        bullet.SetSpeed(_shootSpeed);
    }
}