using UnityEngine;
using UnityEngine.Pool;

public abstract class EntityPool<T> : MonoBehaviour where T : MonoBehaviour
{
    [SerializeField] private T _entityPrefab;
    [SerializeField] private int _poolCapacity = 5;
    [SerializeField] private int _poolSize = 10;

    private ObjectPool<T> _pool;

    protected ObjectPool<T> Pool => _pool;

    private void Awake()
    {
        _pool = new ObjectPool<T>(
            createFunc: () => CreateEntity(),
            actionOnGet: (entity) => PoolGet(entity),
            actionOnRelease: (entity) => PoolRelease(entity),
            actionOnDestroy: (entity) => PoolDestroy(entity),
            collectionCheck: true,
            defaultCapacity: _poolCapacity,
            maxSize: _poolSize);
    }

    private T CreateEntity()
    {
        T obj = Instantiate(_entityPrefab, transform);
        obj.gameObject.SetActive(false);
        return obj;
    }

    protected abstract void PoolGet(T entity);

    protected abstract void PoolRelease(T entity);

    private void PoolDestroy(T entity)
    {
        Destroy(entity);
    }
}
