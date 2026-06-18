using UnityEngine;
using System.Collections.Generic;

public class EnvironmentPool : MonoBehaviour
{
    [System.Serializable]
    public class Pool
    {
        public GameObject prefab;
        public int size = 10;
    }

    [SerializeField] private Pool[] pools;

    private Dictionary<GameObject, Queue<GameObject>> poolDictionary;

    private void Awake()
    {
        poolDictionary = new Dictionary<GameObject, Queue<GameObject>>();

        foreach (var pool in pools)
        {
            Queue<GameObject> objectPool = new Queue<GameObject>();

            for (int i = 0; i < pool.size; i++)
            {
                GameObject obj = Instantiate(pool.prefab, transform);
                obj.SetActive(false);
                objectPool.Enqueue(obj);
            }

            poolDictionary.Add(pool.prefab, objectPool);
        }
    }

    public GameObject GetFromPool(GameObject prefab)
    {
        if (!poolDictionary.ContainsKey(prefab))
        {
            // No pool for this prefab (log removed)
            return null;
        }

        if (poolDictionary[prefab].Count == 0)
        {
            // динамическое расширение
            GameObject obj = Instantiate(prefab, transform);
            obj.SetActive(false);
            poolDictionary[prefab].Enqueue(obj);
        }

        return poolDictionary[prefab].Dequeue();
    }

    public void ReturnToPool(GameObject obj)
    {
        obj.SetActive(false);
        obj.transform.SetParent(transform);

        foreach (var kvp in poolDictionary)
        {
            if (obj.name.StartsWith(kvp.Key.name))
            {
                kvp.Value.Enqueue(obj);
                return;
            }
        }
    }
}
