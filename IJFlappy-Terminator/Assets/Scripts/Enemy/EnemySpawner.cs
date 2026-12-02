using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemySpawner : AbstractSpawner<Enemy>
{
    [SerializeField] private BulletSpawner _bulletSpawner;
    [SerializeField] private Transform _birdTransform;

    private float _xAxisOffsetFromBird = 31f;

    private float _delay = 3f;
    private WaitForSeconds _wait;

    private Coroutine _spawnCoroutine;

    public event Action KilledByBullet;

    protected override void Awake()
    {
        base.Awake();

        _wait = new(_delay);
    }

    private void OnEnable()
    {
        _spawnCoroutine = StartCoroutine(StartPooling());
    }

    private void OnDisable()
    {
        if (_spawnCoroutine != null)
        {
            StopCoroutine(_spawnCoroutine);

            _spawnCoroutine = null;
        }  
    }

    protected override void OnGet(Enemy enemy)
    {
        enemy.Initialize(_bulletSpawner);

        enemy.transform.position = GetRandomPosition();

        enemy.Died += OnDied;

        enemy.gameObject.SetActive(true);
    }

    protected override void OnRelease(Enemy enemy)
    {
        enemy.Died -= OnDied;

        enemy.gameObject.SetActive(false);
    }

    private void OnDied(Enemy enemy, bool killedByBullet)
    {
        if (killedByBullet)
            KilledByBullet?.Invoke();

        Pool.Release(enemy);
    }

    private IEnumerator StartPooling()
    {
        _wait ??= new(_delay);

        while (true)
        {
            Pool.Get();

            yield return _wait;
        }
    }

    private Vector3 GetRandomPosition()
    {
        float minYAxis = -8f;
        float maxYAxis = 9f;

        return new Vector3(_birdTransform.position.x + _xAxisOffsetFromBird,
            Random.Range(minYAxis, maxYAxis), 0);
    }
}