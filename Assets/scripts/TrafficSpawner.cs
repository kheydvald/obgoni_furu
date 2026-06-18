using UnityEngine;
using System.Collections.Generic;

public class TrafficSpawner : MonoBehaviour
{
    [Header("Traffic Settings")]
    [SerializeField] private ObjectPool[] trafficPools;
    [SerializeField] public float minSpawnInterval = 0.5f; // Увеличено для оптимизации
    [SerializeField] public float maxSpawnInterval = 1.5f; // Увеличено для оптимизации
    [SerializeField] public int maxCarsPerLane = 8; // Уменьшено для оптимизации
    [SerializeField] public int minCarsPerWave = 1; // Уменьшено для оптимизации
    [SerializeField] public int maxCarsPerWave = 3; // Уменьшено для оптимизации
    [SerializeField] public int maxCarsPerRow = 3; // Уменьшено для оптимизации
    [SerializeField] private string roadTag = "Road";
    [SerializeField] private string laneTag = "Lane";
    [SerializeField] private float minSpawnDistanceFromPlayer = 40f;
    [SerializeField] private float maxSpawnDistanceFromPlayer = 120f;
    [SerializeField] private float laneLength = 300f;

    [Header("Collision Check")]
    [SerializeField] private LayerMask carLayer;
    [SerializeField] private int maxSpawnAttempts = 3; // Уменьшено для оптимизации
    [SerializeField] private float playerBuffer = 1f;
    [SerializeField] private float spawnXBuffer = 1.5f;
    [SerializeField] private float spawnZBuffer = 4f;

    [Header("Оптимизация")]
    [SerializeField] private int laneCheckFrameInterval = 30; // Проверка полос каждые 30 кадров
    [SerializeField] private int cleanupFrameInterval = 15; // Очистка каждые 15 кадров

    [Header("Автоудаление машин")]
    [SerializeField] private float destroyDistanceBehind = 80f;

    private Transform[] lanes;
    private float timer;
    private float currentSpawnInterval;
    public List<GameObject> activeCars = new List<GameObject>();

    private Transform player;
    private int frameCount;

    private float defaultMinSpawnInterval;
    private float defaultMaxSpawnInterval;
    private int defaultMinCarsPerWave;
    private int defaultMaxCarsPerWave;
    private int defaultMaxCarsPerLane;
    private int defaultMaxCarsPerRow;

    private void Awake()
    {
        defaultMinSpawnInterval = minSpawnInterval;
        defaultMaxSpawnInterval = maxSpawnInterval;
        defaultMinCarsPerWave = minCarsPerWave;
        defaultMaxCarsPerWave = maxCarsPerWave;
        defaultMaxCarsPerLane = maxCarsPerLane;
        defaultMaxCarsPerRow = maxCarsPerRow;
    }

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (player == null)
            return;

        FindLanesFromRoads();
        SetRandomSpawnInterval();
    }

    private void Update()
    {
        if (player == null || lanes == null || lanes.Length == 0) return;

        frameCount++;

        // ОПТИМИЗАЦИЯ: Проверяем полосы каждые N кадров вместо каждого кадра
        if (frameCount % laneCheckFrameInterval == 0)
        {
            FindLanesFromRoads();
        }

        timer += Time.deltaTime;
        if (timer >= currentSpawnInterval)
        {
            TrySpawnTraffic();
            timer = 0f;
            SetRandomSpawnInterval();
        }

        // ОПТИМИЗАЦИЯ: Очистка каждые M кадров вместо каждого кадра
        if (frameCount % cleanupFrameInterval == 0)
        {
            CleanUpReturnedCars();
            RemoveCarsBehindPlayer();
        }
    }

    private void FindLanesFromRoads()
    {
        GameObject[] roadObjects = GameObject.FindGameObjectsWithTag(roadTag);
        List<Transform> laneList = new List<Transform>();

        foreach (GameObject road in roadObjects)
        {
            if (road.transform.position.z > player.position.z - 100f)
            {
                foreach (Transform child in road.transform)
                {
                    if (child.CompareTag(laneTag))
                        laneList.Add(child);
                }
            }
        }

        lanes = laneList.ToArray();
    }

    private void SetRandomSpawnInterval()
    {
        currentSpawnInterval = Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    private void TrySpawnTraffic()
    {
        if (lanes.Length == 0) return;

        List<int> validLaneIndices = new List<int>();

        for (int i = 0; i < lanes.Length; i++)
        {
            if (lanes[i] == null) continue;

            Vector3 spawnPoint = FindSpawnPointOnLane(lanes[i].position, player.position);
            float distanceToPlayer = Vector3.Distance(spawnPoint, player.position);

            bool isInRange = distanceToPlayer >= minSpawnDistanceFromPlayer &&
                             distanceToPlayer <= maxSpawnDistanceFromPlayer;
            int carsInLane = GetCarsInLane(i);
            bool hasSpace = carsInLane < maxCarsPerLane;

            if (isInRange && hasSpace)
                validLaneIndices.Add(i);
        }

        if (validLaneIndices.Count > 0)
        {
            int carsToSpawn = Random.Range(minCarsPerWave, maxCarsPerWave + 1);
            carsToSpawn = Mathf.Min(carsToSpawn, validLaneIndices.Count, maxCarsPerRow);

            for (int c = 0; c < carsToSpawn && validLaneIndices.Count > 0; c++)
            {
                int laneIndex = validLaneIndices[Random.Range(0, validLaneIndices.Count)];
                SpawnTraffic(laneIndex);
                validLaneIndices.Remove(laneIndex);
            }
        }
    }

    private Vector3 FindSpawnPointOnLane(Vector3 lanePosition, Vector3 playerPosition)
    {
        float randomDistance = Random.Range(minSpawnDistanceFromPlayer, maxSpawnDistanceFromPlayer);
        float spawnPointZ = playerPosition.z + randomDistance;

        float laneStartZ = lanePosition.z - laneLength / 2f;
        float laneEndZ = lanePosition.z + laneLength / 2f;
        spawnPointZ = Mathf.Clamp(spawnPointZ, laneStartZ, laneEndZ);

        return new Vector3(lanePosition.x, lanePosition.y, spawnPointZ);
    }

    private void SpawnTraffic(int laneIndex)
    {
        if (trafficPools.Length == 0 || lanes[laneIndex] == null) return;

        int poolIndex = Random.Range(0, trafficPools.Length);
        ObjectPool pool = trafficPools[poolIndex];

        bool spawned = false;
        int attempts = 0;

        while (!spawned && attempts < maxSpawnAttempts)
        {
            attempts++;

            Vector3 spawnPosition = FindSpawnPointOnLane(lanes[laneIndex].position, player.position);
            GameObject prefab = pool.PeekPrefab();
            BoxCollider prefabCollider = prefab.GetComponent<BoxCollider>();

            if (prefabCollider != null)
            {
                Vector3 worldCenter = spawnPosition + prefabCollider.center;
                Vector3 halfExtents = prefabCollider.size * 0.5f + new Vector3(playerBuffer, 0, 0);

                Collider[] hits = Physics.OverlapBox(worldCenter, halfExtents, Quaternion.identity, carLayer);
                if (hits.Length > 0)
                    continue;

                bool tooClose = false;
                foreach (var existingCar in activeCars)
                {
                    if (existingCar == null) continue;
                    float distX = Mathf.Abs(existingCar.transform.position.x - spawnPosition.x);
                    float distZ = Mathf.Abs(existingCar.transform.position.z - spawnPosition.z);

                    if (distX < spawnXBuffer && distZ < spawnZBuffer)
                    {
                        tooClose = true;
                        break;
                    }
                }
                if (tooClose)
                    continue;

                int carsOnThisRow = 0;
                foreach (var existingCar in activeCars)
                {
                    if (existingCar != null &&
                        Mathf.Abs(existingCar.transform.position.z - spawnPosition.z) < prefabCollider.size.z)
                    {
                        carsOnThisRow++;
                    }
                }

                if (carsOnThisRow >= maxCarsPerRow)
                    continue;
            }

            GameObject spawnedCar = pool.GetObject(spawnPosition, Quaternion.identity);
            activeCars.Add(spawnedCar);
            spawned = true;
        }
    }

    private int GetCarsInLane(int laneIndex)
    {
        if (lanes[laneIndex] == null) return 0;

        int count = 0;
        foreach (var car in activeCars)
        {
            if (car != null &&
                Mathf.Abs(car.transform.position.x - lanes[laneIndex].position.x) < 2f &&
                Mathf.Abs(car.transform.position.z - lanes[laneIndex].position.z) < 100f)
            {
                count++;
            }
        }
        return count;
    }

    private void CleanUpReturnedCars()
    {
        for (int i = activeCars.Count - 1; i >= 0; i--)
        {
            if (activeCars[i] == null || !activeCars[i].activeInHierarchy)
                activeCars.RemoveAt(i);
        }
    }

    private void RemoveCarsBehindPlayer()
    {
        if (player == null) return;

        for (int i = activeCars.Count - 1; i >= 0; i--)
        {
            if (activeCars[i] == null) 
            {
                activeCars.RemoveAt(i);
                continue;
            }

            float distanceBehind = player.position.z - activeCars[i].transform.position.z;
            
            if (distanceBehind > destroyDistanceBehind)
            {
                activeCars[i].SetActive(false);
                activeCars.RemoveAt(i);
            }
        }
    }

    public void ResetSpawner()
    {
        minSpawnInterval = defaultMinSpawnInterval;
        maxSpawnInterval = defaultMaxSpawnInterval;
        minCarsPerWave = defaultMinCarsPerWave;
        maxCarsPerWave = defaultMaxCarsPerWave;
        maxCarsPerLane = defaultMaxCarsPerLane;
        maxCarsPerRow = defaultMaxCarsPerRow;

        timer = 0f;
        activeCars.Clear();
    }

    private void OnDrawGizmosSelected()
    {
        if (player != null)
        {
            Gizmos.color = Color.magenta;
            Vector3 behindPoint = player.position - Vector3.forward * destroyDistanceBehind;
            Gizmos.DrawWireCube(behindPoint, new Vector3(30f, 5f, 1f));
            Gizmos.DrawLine(player.position, behindPoint);
        }
    }
}