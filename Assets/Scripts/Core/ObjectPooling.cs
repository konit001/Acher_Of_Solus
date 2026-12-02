using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

    [System.Serializable]
    public class Pool
    {
        public GameObject prefab;
        public int size;
    }

public class ObjectPooling : MonoBehaviour
{
    #region Singleton 
    public static ObjectPooling Instance;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            poolDictionary = new Dictionary<GameObject, Queue<GameObject>>();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion 

    public List<Pool> pools;
    public Dictionary<GameObject, Queue<GameObject>> poolDictionary;
    public int defaultPoolSize = 10;

    void Start()
    {
        foreach (Pool pool in pools)
        {
            CreatePool(pool.prefab, pool.size);
        }
    }

    private Queue<GameObject> CreatePool(GameObject prefab, int size)
    {
        Queue<GameObject> objectPool = new Queue<GameObject>();

        Transform poolParent = new GameObject (prefab.name + " Pool").transform;
        poolParent.SetParent(transform);

        for (int i = 0; i < size; i++)
        {
            GameObject obj = Instantiate(prefab , poolParent);
            obj.SetActive(false);
            objectPool.Enqueue(obj);
        }

        poolDictionary.Add(prefab, objectPool);
        return objectPool;
    }

    public GameObject SpawnFromPool(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (prefab == null) return null;

        if (!poolDictionary.TryGetValue(prefab, out Queue<GameObject> objectPool))
        {
            objectPool = CreatePool(prefab, defaultPoolSize);
        }

        GameObject objToSpawn = objectPool.Dequeue();

        if (objToSpawn.activeInHierarchy)
        {
            objectPool.Enqueue(objToSpawn);
            objToSpawn = Instantiate(prefab, objToSpawn.transform.parent);
        }

        objToSpawn.SetActive(true);
        objToSpawn.transform.position = position;
        objToSpawn.transform.rotation = rotation;

        IPooledObject pooledObj = objToSpawn.GetComponent<IPooledObject>();
        if (pooledObj != null)
        {
            pooledObj.OnObjectSpawn();
        }

        objectPool.Enqueue(objToSpawn);

        return objToSpawn;
    }
}

public interface IPooledObject
{
    void OnObjectSpawn();
}