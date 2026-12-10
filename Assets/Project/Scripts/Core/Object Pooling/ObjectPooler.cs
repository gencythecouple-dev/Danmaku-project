using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

public static class ObjectPooler
{
    private static readonly Dictionary<GameObject, ObjectPool<GameObject>> pools = new Dictionary<GameObject, ObjectPool<GameObject>>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Initialize()
    {
        pools.Clear();
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    private static void OnSceneUnloaded(Scene scene)
    {
        pools.Clear();
    }

    public static T Get<T>(T prefab, Vector3 position, Quaternion rotation) where T : Component
    {
        return Get(prefab.gameObject, position, rotation).GetComponent<T>();
    }

    public static GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (!pools.TryGetValue(prefab, out ObjectPool<GameObject> pool))
        {
            pool = CreatePool(prefab);
            pools[prefab] = pool;
        }

        GameObject instance = pool.Get();
        instance.transform.SetPositionAndRotation(position, rotation);
        instance.SetActive(true);
        return instance;
    }

    public static void Release(GameObject instance)
    {
        if (instance == null) return;

        if (instance.TryGetComponent(out PoolMember member) && member.Owner != null)
        {
            if (instance.activeSelf) member.Owner.Release(instance);
            return;
        }

        Object.Destroy(instance);
    }

    private static ObjectPool<GameObject> CreatePool(GameObject prefab)
    {
        Transform container = new GameObject("Pool " + prefab.name).transform;
        ObjectPool<GameObject> pool = null;

        pool = new ObjectPool<GameObject>(
            createFunc: () =>
            {
                GameObject instance = Object.Instantiate(prefab, container);
                instance.SetActive(false);
                instance.AddComponent<PoolMember>().Owner = pool;
                return instance;
            },
            actionOnRelease: instance => instance.SetActive(false),
            actionOnDestroy: DestroyInstance,
            collectionCheck: false,
            defaultCapacity: 64,
            maxSize: 2000);

        return pool;
    }

    private static void DestroyInstance(GameObject instance)
    {
        if (instance == null) return;

        if (Application.isPlaying) Object.Destroy(instance);
        else Object.DestroyImmediate(instance);
    }
}