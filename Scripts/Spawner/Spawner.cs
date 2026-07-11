using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public abstract class Spawner<T> : SpawnerStatsProvider where T : PlatformActivatedObject
{
    [SerializeField] private T _prefab;
    [SerializeField] private int _poolCapacity = 10;
    [SerializeField] private int _poolMaxSize = 20;
    [SerializeField] private float _fallTimeout = 10f;

    private ObjectPool<T> _pool;

    public override int ActiveCount => Pool.CountActive;
    private ObjectPool<T> Pool => _pool ??= CreatePool();

    protected T Spawn()
    {
        T instance = Pool.Get();
        NotifyStatsChanged();
        StartCoroutine(FallTimeoutRoutine(instance));

        return instance;
    }

    protected void Release(T instance)
    {
        Pool.Release(instance);
        NotifyStatsChanged();
    }

    protected abstract void OnGet(T instance);
    protected abstract void OnRelease(T instance);

    private ObjectPool<T> CreatePool()
    {
        return new ObjectPool<T>
        (
            createFunc: CreateObject,
            actionOnGet: HandleGet,
            actionOnRelease: HandleRelease,
            actionOnDestroy: instance => Destroy(instance.gameObject),
            collectionCheck: true,
            defaultCapacity: _poolCapacity,
            maxSize: _poolMaxSize
        );
    }

    private T CreateObject()
    {
        TotalCreatedCount++;

        return Instantiate(_prefab);
    }

    private void HandleGet(T instance)
    {
        TotalSpawnedCount++;
        instance.gameObject.SetActive(true);

        OnGet(instance);
    }

    private void HandleRelease(T instance)
    {
        OnRelease(instance);
        instance.gameObject.SetActive(false);
    }

    private IEnumerator FallTimeoutRoutine(T instance)
    {
        yield return new WaitForSeconds(_fallTimeout);

        if (instance.gameObject.activeSelf)
            Release(instance);
    }
}