using UnityEngine;
using System.Collections.Generic;

public class EnvironmentSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] environmentPrefabs; // деревья, знаки, камни
    [SerializeField] private Transform[] environmentSpots;    // споты для окружения

    private List<GameObject> spawnedObjects = new List<GameObject>();

    // Ссылка на глобальный пул окружения
    private EnvironmentPool pool;

    private void Awake()
    {
        // Используем новый метод вместо устаревшего FindObjectOfType
        pool = Object.FindFirstObjectByType<EnvironmentPool>();
        if (pool == null)
        {
            // EnvironmentPool not found (log removed)
        }
    }

    public void SpawnEnvironment()
    {
        ClearEnvironment();

        foreach (var spot in environmentSpots)
        {
            if (Random.value > 0.5f) // шанс появления
            {
                int index = Random.Range(0, environmentPrefabs.Length);
                GameObject obj = pool.GetFromPool(environmentPrefabs[index]);
                obj.transform.SetPositionAndRotation(spot.position, spot.rotation);
                obj.transform.SetParent(transform); // привязываем к сегменту
                obj.SetActive(true);

                spawnedObjects.Add(obj);
            }
        }
    }

    public void ClearEnvironment()
    {
        foreach (var obj in spawnedObjects)
        {
            pool.ReturnToPool(obj);
        }
        spawnedObjects.Clear();
    }
}
