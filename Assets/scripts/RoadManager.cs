using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public class ImprovedRoadManager : MonoBehaviour
{
    [SerializeField] private GameObject roadPrefab;
    [SerializeField] private int initialRoadCount = 5;
    [SerializeField] private float roadLength = 50f;
    [SerializeField] private Transform player;
    [Header("Startup")]
    [Tooltip("Number of FixedUpdate ticks to wait after spawning initial road segments before signaling roads ready (gives physics/colliders time to register)")]
    [SerializeField] private int readyFixedUpdates = 10;

    private Queue<GameObject> roadPool = new Queue<GameObject>();
    private List<GameObject> activeRoads = new List<GameObject>();
    private float spawnZ;
    private bool roadsReady = false;

    [Header("Events")]
    public UnityEvent onRoadsReady;

    private void Start()
    {
        // Создаём стартовые сегменты
        for (int i = 0; i < initialRoadCount; i++)
        {
            SpawnRoad();
        }
        // Начальная инициализация завершена — ждём несколько FixedUpdate, чтобы физика успела зарегистрировать коллайдеры, затем уведомим подписчиков
        StartCoroutine(NotifyRoadsReadyAfterPhysics());
    }

    private System.Collections.IEnumerator NotifyRoadsReadyAfterPhysics()
    {
        // Wait a few FixedUpdate frames to give physics time to register spawned colliders
        for (int i = 0; i < Mathf.Max(1, readyFixedUpdates); i++)
            yield return new WaitForFixedUpdate();

        // Ensure transforms are synced
        Physics.SyncTransforms();

        roadsReady = true;
        if (onRoadsReady != null)
            onRoadsReady.Invoke();
    }

    // Публичный флаг для проверки внешним кодом
    public bool RoadsReady => roadsReady;

    private void Update()
    {
        if (player == null || activeRoads.Count == 0) return;

        // Когда игрок проходит достаточно далеко - переставляем сегменты
        if (player.position.z - activeRoads[0].transform.position.z > roadLength)
        {
            RecycleRoad();
        }
    }

    private void SpawnRoad()
    {
        GameObject road;

        if (roadPool.Count > 0)
        {
            road = roadPool.Dequeue();
            road.SetActive(true);
        }
        else
        {
            road = Instantiate(roadPrefab, Vector3.zero, Quaternion.identity);
        }

        road.transform.position = new Vector3(0, 0, spawnZ);
        spawnZ += roadLength;

        // Спавним окружение для сегмента
        var envSpawner = road.GetComponent<EnvironmentSpawner>();
        if (envSpawner != null)
        {
            envSpawner.SpawnEnvironment();
        }

        activeRoads.Add(road);
    }

    private void RecycleRoad()
    {
        GameObject oldRoad = activeRoads[0];
        activeRoads.RemoveAt(0);

        // Чистим окружение перед возвратом в пул
        var envSpawner = oldRoad.GetComponent<EnvironmentSpawner>();
        if (envSpawner != null)
        {
            envSpawner.ClearEnvironment();
        }

        oldRoad.SetActive(false);
        roadPool.Enqueue(oldRoad);

        // Спавним новый сегмент
        SpawnRoad();
    }
}
