using System.Collections;
using Random = UnityEngine.Random;
using UnityEngine;

public class EnemySpawner : SpawnerGeneric<Enemy>
{
    [SerializeField] private Transform _birdPosition;

    private float _xAxisOffsetFromBird = 25f;

    private float _delay = 3f;
    private WaitForSeconds _wait;

    private void Start()
    {
        _wait = new(_delay);

       StartCoroutine(StartPooling());
    }

    protected override void OnGet(Enemy enemy)
    {
        enemy.transform.position = GetRandomPosition();

        enemy.Died += OnDied;

        enemy.gameObject.SetActive(true);
    }

    protected override void OnRelease(Enemy enemy)
    {
        enemy.Died -= OnDied;

        enemy.gameObject.SetActive(false);
    }

    private void OnDied(Enemy enemy)
    {
        Pool.Release(enemy);
    }

    private IEnumerator StartPooling()
    {
        while (enabled)
        {
            Pool.Get();

            yield return _wait;
        }
    }

    private Vector3 GetRandomPosition()
    {
        float minYAxis = -9f;
        float maxYAxis = 9f;

        return new Vector3(_birdPosition.position.x + _xAxisOffsetFromBird,
            Random.Range(minYAxis, maxYAxis), 0);
    }
}