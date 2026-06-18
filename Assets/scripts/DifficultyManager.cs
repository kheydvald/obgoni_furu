using UnityEngine;

[System.Serializable]
public class DifficultySettings
{
    [Header("Spawn Interval")]
    public float minSpawnIntervalStep = 0.05f;
    public float maxSpawnIntervalStep = 0.05f;
    public float minSpawnIntervalLimit = 0.2f;
    public float maxSpawnIntervalLimit = 0.3f;

    [Header("Player Speed")]
    public float speedIncreasePerOvertake = 0.1f;
}

public class DifficultyManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TrafficSpawner trafficSpawner;
    [SerializeField] private PlayerController player;
    [SerializeField] private OvertakeCounter overtakeCounter;

    [Header("Difficulty Timers")]
    [SerializeField] private float difficultyTick = 10f;

    [Header("Settings")]
    [SerializeField] private DifficultySettings settings = new DifficultySettings();

    private float timer;
    private int lastOvertakeCount = 0;
    
    // Публичные свойства для системы сохранений
    public float DifficultyTimer => timer;
    public int LastOvertakeCount => lastOvertakeCount;

    private float initialMinSpawnInterval;
    private float initialMaxSpawnInterval;
    private int initialMinCarsPerWave;
    private int initialMaxCarsPerWave;
    private int initialMaxCarsPerLane;

    private void Awake()
    {
        if (trafficSpawner != null)
        {
            initialMinSpawnInterval = trafficSpawner.minSpawnInterval;
            initialMaxSpawnInterval = trafficSpawner.maxSpawnInterval;
            initialMinCarsPerWave = trafficSpawner.minCarsPerWave;
            initialMaxCarsPerWave = trafficSpawner.maxCarsPerWave;
            initialMaxCarsPerLane = trafficSpawner.maxCarsPerLane;
        }
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= difficultyTick && trafficSpawner != null)
        {
            trafficSpawner.minSpawnInterval = Mathf.Max(trafficSpawner.minSpawnInterval - settings.minSpawnIntervalStep, settings.minSpawnIntervalLimit);
            trafficSpawner.maxSpawnInterval = Mathf.Max(trafficSpawner.maxSpawnInterval - settings.maxSpawnIntervalStep, settings.maxSpawnIntervalLimit);
            timer = 0f;
        }

        if (player != null && overtakeCounter != null)
        {
            int newOvertakes = overtakeCounter.OvertakeCount - lastOvertakeCount;
            if (newOvertakes > 0)
            {
                player.AdjustSpeed(newOvertakes * settings.speedIncreasePerOvertake);
                lastOvertakeCount = overtakeCounter.OvertakeCount;
            }
        }
    }

    public void ResetDifficulty()
    {
        timer = 0f;
        lastOvertakeCount = 0;
        if (trafficSpawner != null)
        {
            trafficSpawner.minSpawnInterval = initialMinSpawnInterval;
            trafficSpawner.maxSpawnInterval = initialMaxSpawnInterval;
            trafficSpawner.minCarsPerWave = initialMinCarsPerWave;
            trafficSpawner.maxCarsPerWave = initialMaxCarsPerWave;
            trafficSpawner.maxCarsPerLane = initialMaxCarsPerLane;
        }
    }
    
    // Методы для системы сохранений
    public void LoadDifficultySettings(float minSpawnInterval, float maxSpawnInterval, 
                                     int minCarsPerWave, int maxCarsPerWave, 
                                     int maxCarsPerLane, float difficultyTimer, int lastOvertakeCount)
    {
        if (trafficSpawner != null)
        {
            trafficSpawner.minSpawnInterval = minSpawnInterval;
            trafficSpawner.maxSpawnInterval = maxSpawnInterval;
            trafficSpawner.minCarsPerWave = minCarsPerWave;
            trafficSpawner.maxCarsPerWave = maxCarsPerWave;
            trafficSpawner.maxCarsPerLane = maxCarsPerLane;
        }
        
        this.timer = difficultyTimer;
        this.lastOvertakeCount = lastOvertakeCount;
    }
    
    public void GetCurrentDifficultySettings(out float minSpawnInterval, out float maxSpawnInterval,
                                           out int minCarsPerWave, out int maxCarsPerWave,
                                           out int maxCarsPerLane)
    {
        if (trafficSpawner != null)
        {
            minSpawnInterval = trafficSpawner.minSpawnInterval;
            maxSpawnInterval = trafficSpawner.maxSpawnInterval;
            minCarsPerWave = trafficSpawner.minCarsPerWave;
            maxCarsPerWave = trafficSpawner.maxCarsPerWave;
            maxCarsPerLane = trafficSpawner.maxCarsPerLane;
        }
        else
        {
            minSpawnInterval = maxSpawnInterval = 1f;
            minCarsPerWave = maxCarsPerWave = 1;
            maxCarsPerLane = 1;
        }
    }
}