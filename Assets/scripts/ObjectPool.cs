using UnityEngine;
using System.Collections.Generic;

public class ObjectPool : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private int poolSize = 10;
    [SerializeField] private bool prewarmOnAwake = true;
    [SerializeField] private bool expandIfEmpty = true; // Можно ли расширять пул

    private Queue<GameObject> pool = new Queue<GameObject>();
    private Transform poolParent;
    private int totalCreated = 0;

    private void Awake()
    {
        // Создаем родителя для объектов пула
        poolParent = new GameObject($"{prefab.name}_Pool").transform;
        poolParent.SetParent(transform);
        
        if (prewarmOnAwake)
            PrewarmPool();
    }

    private void PrewarmPool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            CreateNewObject();
        }
    }

    private GameObject CreateNewObject()
    {
        GameObject obj = Instantiate(prefab, poolParent);
        obj.SetActive(false);
        pool.Enqueue(obj);
        totalCreated++;
        return obj;
    }

    public GameObject GetObject(Vector3 position, Quaternion rotation)
    {
        GameObject obj;
        
        if (pool.Count == 0)
        {
            if (expandIfEmpty)
            {
                // Создаем новый объект если пул пуст
                obj = CreateNewObject();
                // Pool expanded (log removed)
            }
            else
            {
                // Pool empty (log removed)
                return null;
            }
        }
        else
        {
            obj = pool.Dequeue();
        }
        
        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);
        return obj;
    }

    public void ReturnObject(GameObject obj)
    {
        if (obj == null) return;
        
        obj.SetActive(false);
        obj.transform.SetParent(poolParent);
        pool.Enqueue(obj);
    }

    public GameObject PeekPrefab()
    {
        return prefab;
    }

    // Новый метод для проверки принадлежности пулу
    public bool IsFromThisPool(GameObject obj)
    {
        return obj != null && obj.transform.parent == poolParent;
    }

    public int GetActiveCount()
    {
        return totalCreated - pool.Count;
    }

    public int GetPoolSize()
    {
        return totalCreated;
    }
}