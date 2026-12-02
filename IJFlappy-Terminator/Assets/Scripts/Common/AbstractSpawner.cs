using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

public abstract class AbstractSpawner<T> : MonoBehaviour where T : Component
{
    [SerializeField] private List<T> _items;
    [SerializeField] private int _poolCapacity = 10;
    [SerializeField] private int _poolMaxSize = 30;
    [SerializeField] private bool _poolPrewarm = false;

    protected ObjectPool<T> Pool { get; private set; }

    private readonly HashSet<T> _activeItems = new();

    protected virtual void Awake()
    {
        Pool = new ObjectPool<T>
        (
            createFunc: () => OnCreate(),
            actionOnGet: (item) =>
            {
                _activeItems.Add(item);

                OnGet(item);
            },
            actionOnRelease: (item) =>
            {
                _activeItems.Remove(item);

                OnRelease(item);
            },
            actionOnDestroy: (item) => Destroy(item),
#if UNITY_EDITOR
            collectionCheck: true,
#else
            collectionCheck: false,
#endif
            defaultCapacity: _poolCapacity,
            maxSize: _poolMaxSize
        );

        if (ShouldPrewarm())
        {
            for (int i = 0; i < _poolCapacity; i++)
            {
                Pool.Release(OnCreate());
            }
        }
    }

    protected virtual void OnDestroy()
    {
        Pool?.Clear();
    }

    public void ClearAllActive()
    {
        T[] temps = new T[_activeItems.Count];

        _activeItems.CopyTo(temps);

        foreach (T temp in temps)
            Pool.Release(temp);
    }

    protected virtual bool ShouldPrewarm() => _poolPrewarm;

    protected abstract void OnGet(T item);

    protected abstract void OnRelease(T item);

    private T OnCreate()
    {
        int minRandom = 0;
        int maxRandom = _items.Count;

        T item = Instantiate(_items[Random.Range(minRandom, maxRandom)]);

        return item;
    }
}