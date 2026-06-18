using UnityEngine;
using System.Collections.Generic;

public class FuelSpawner : MonoBehaviour
{
    [Header("Настройки спавна")]
    [SerializeField] private GameObject fuelPrefab;
    [SerializeField] private float spawnInterval = 10f;
    [SerializeField] private float minSpawnDistanceFromPlayer = 50f;
    [SerializeField] private float maxSpawnDistanceFromPlayer = 200f;
    [SerializeField] private string roadTag = "Road";
    [SerializeField] private string laneTag = "Lane";
    [SerializeField] private float laneLength = 300f;
    [SerializeField] private float minFuelDistanceZ = 10f;

    [Header("Строгие ограничения")]
    [SerializeField] private bool strictXSeparation = true;
    [SerializeField] private float minFuelDistanceX = 0.1f;

    [Header("Проверка коллайдеров")]
    [SerializeField] private LayerMask obstacleLayers = 1;
    [SerializeField] private float checkRadius = 2f;
    [SerializeField] private int maxSpawnAttempts = 3;
    [SerializeField] private float xOffsetRange = 3f;

    [Header("Автоудаление позади игрока")]
    [SerializeField] private float destroyDistanceBehind = 50f; // дистанция позади для удаления

    [Header("Ссылки")]
    [SerializeField] private Transform player;

    private Transform[] lanes;
    private float timer;
    private float lastLaneSearchTime;
    private float laneSearchInterval = 1f;

    private List<GameObject> spawnedFuels = new List<GameObject>();

    private void Update()
    {
        if (player == null || fuelPrefab == null)
            return;

        if (Time.time - lastLaneSearchTime > laneSearchInterval)
        {
            FindLanesFromRoads();
            lastLaneSearchTime = Time.time;
        }

        if (lanes == null || lanes.Length == 0)
            return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            TrySpawnFuel();
            timer = 0f;
        }

        CleanUpDestroyedFuels();
        RemoveFuelsBehindPlayer(); // Новый метод - удаляем канистры позади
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

    private void TrySpawnFuel()
    {
        if (lanes.Length == 0) return;

        for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
        {
            int laneIndex = Random.Range(0, lanes.Length);
            Transform lane = lanes[laneIndex];

            Vector3 spawnPos = FindSpawnPosition(lane);
            
            if (spawnPos != Vector3.zero && IsPositionValid(spawnPos))
            {
                SpawnFuelAtPosition(spawnPos);
                return;
            }
        }
    }

    private Vector3 FindSpawnPosition(Transform lane)
    {
        float spawnZ = player.position.z + Random.Range(minSpawnDistanceFromPlayer, maxSpawnDistanceFromPlayer);

        float laneStartZ = lane.position.z - laneLength / 2f;
        float laneEndZ = lane.position.z + laneLength / 2f;
        spawnZ = Mathf.Clamp(spawnZ, laneStartZ, laneEndZ);

        float fuelYOffset = 4f;
        Vector3 basePos = new Vector3(lane.position.x, lane.position.y + fuelYOffset, spawnZ);

        if (IsPositionValid(basePos))
            return basePos;

        for (int offsetAttempt = 0; offsetAttempt < 3; offsetAttempt++)
        {
            float xOffset = Random.Range(-xOffsetRange, xOffsetRange);
            Vector3 offsetPos = new Vector3(basePos.x + xOffset, basePos.y, basePos.z);
            
            if (IsPositionValid(offsetPos))
                return offsetPos;
        }

        return Vector3.zero;
    }

    private bool IsPositionValid(Vector3 position)
    {
        foreach (var fuel in spawnedFuels)
        {
            if (fuel == null) continue;
            
            float distX = Mathf.Abs(fuel.transform.position.x - position.x);
            float distZ = Mathf.Abs(fuel.transform.position.z - position.z);
            
            if (strictXSeparation && distX < minFuelDistanceX)
                return false;
            
            if (distZ < minFuelDistanceZ)
                return false;
        }

        Collider[] colliders = Physics.OverlapSphere(position, checkRadius, obstacleLayers);
        
        foreach (var collider in colliders)
        {
            if (collider.isTrigger) continue;
            if (collider.transform == player) continue;
            
            return false;
        }

        return true;
    }

    private void SpawnFuelAtPosition(Vector3 position)
    {
        GameObject newFuel = Instantiate(fuelPrefab, position, Quaternion.identity);
        spawnedFuels.Add(newFuel);
        
        // Spawned fuel (log removed)
    }

    private void CleanUpDestroyedFuels()
    {
        for (int i = spawnedFuels.Count - 1; i >= 0; i--)
        {
            if (spawnedFuels[i] == null)
                spawnedFuels.RemoveAt(i);
        }
    }

    /// <summary>
    /// Удаляет все канистры, которые остались позади игрока
    /// </summary>
    private void RemoveFuelsBehindPlayer()
    {
        if (player == null) return;

        for (int i = spawnedFuels.Count - 1; i >= 0; i--)
        {
            if (spawnedFuels[i] == null)
            {
                spawnedFuels.RemoveAt(i);
                continue;
            }

            // Если канистра позади игрока на указанную дистанцию - удаляем
            float distanceBehind = player.position.z - spawnedFuels[i].transform.position.z;
            
            if (distanceBehind > destroyDistanceBehind)
            {
                // Destroyed fuel behind player (log removed)
                Destroy(spawnedFuels[i]);
                spawnedFuels.RemoveAt(i);
            }
        }
    }

    public void RefreshLanes()
    {
        FindLanesFromRoads();
    }

    // Визуализация в редакторе
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        foreach (var fuel in spawnedFuels)
        {
            if (fuel != null)
                Gizmos.DrawWireSphere(fuel.transform.position, checkRadius);
        }

        // Показываем зону удаления позади игрока
        if (player != null)
        {
            Gizmos.color = Color.red;
            Vector3 behindPoint = player.position - Vector3.forward * destroyDistanceBehind;
            Gizmos.DrawWireCube(behindPoint, new Vector3(20f, 5f, 1f));
            Gizmos.DrawLine(player.position, behindPoint);
        }
    }
}