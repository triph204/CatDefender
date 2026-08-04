using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class EnemyPoolManager : MonoBehaviour
{
    public static EnemyPoolManager Instance;

    private readonly Dictionary<GameObject, ObjectPool<GameObject>> pools =
        new Dictionary<GameObject, ObjectPool<GameObject>>();

    private readonly Dictionary<GameObject, ObjectPool<GameObject>> lookup =
        new Dictionary<GameObject, ObjectPool<GameObject>>();

    [SerializeField] int defaultCapacity = 20;
    [SerializeField] int maxCapacity = 200;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    ObjectPool<GameObject> CreatePool(GameObject prefab)
    {
        return new ObjectPool<GameObject>(

            () =>
            {
                GameObject obj = Instantiate(prefab);
                obj.SetActive(false);
                return obj;
            },

            obj =>
            {
                lookup[obj] = pools[prefab];
                obj.SetActive(true);
            },

            obj =>
            {
                obj.SetActive(false);
            },

            obj =>
            {
                lookup.Remove(obj);
                Destroy(obj);
            },

            true,
            defaultCapacity,
            maxCapacity
        );
    }

    public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (!pools.ContainsKey(prefab))
        {
            pools[prefab] = CreatePool(prefab);
        }

        GameObject obj = pools[prefab].Get();

        obj.transform.SetPositionAndRotation(position, rotation);

        return obj;
    }

    public void Despawn(GameObject obj)
    {
        if (lookup.TryGetValue(obj, out var pool))
        {
            pool.Release(obj);
        }
        else
        {
            Destroy(obj);
        }
    }
}