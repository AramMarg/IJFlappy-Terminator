using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

public abstract class SpawnerGeneric<T> : MonoBehaviour where T : Component
{
    [SerializeField] protected List<T> Items;
    [SerializeField] protected int PoolCapacity;
    [SerializeField] protected int PoolMaxSize;

    protected ObjectPool<T> Pool;

    private void Awake()
    {
        Pool = new ObjectPool<T>
        (
            createFunc: () => OnCreate(),
            actionOnGet: (item) => OnGet(item),
            actionOnRelease: (item) => OnRelease(item),
            actionOnDestroy: (item) => Destroy(item),
            collectionCheck: true,
            defaultCapacity: PoolCapacity,
            maxSize: PoolMaxSize
        );
    }

    protected abstract void OnGet(T item);

    protected abstract void OnRelease(T item);

    private T OnCreate()
    {
        int minRandom = 0;
        int maxRandom = Items.Count;

        T item = Instantiate(Items[Random.Range(minRandom, maxRandom)]);

        return item;
    }
}