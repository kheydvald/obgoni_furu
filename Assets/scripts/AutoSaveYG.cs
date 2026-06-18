using UnityEngine;
using YG;

public class AutoSaveYG : MonoBehaviour
{
    [Header("Настройки автосохранения")]
    [Tooltip("Интервал автосохранения в секундах")]
    public float saveInterval = 7f; // Изменено на 7 секунд

    [Header("Ссылки на менеджеры")]
    [SerializeField] private FuelManager fuelManager;
    [SerializeField] private OvertakeCounter overtakeCounter;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private DifficultyManager difficultyManager;
    
    [Header("Ссылки на UI")]
    [SerializeField] private PlayerHealthUI playerHealthUI;

    private float timer;
    private bool isInitialized = false;

    private void Start()
    {
        timer = 0f;
        InitializeReferences();
        
        // Загружаем данные при старте игры с небольшой задержкой
        Invoke(nameof(LoadGameData), 0.1f);
    }

    private void InitializeReferences()
    {
        // Автоматически находим компоненты если не назначены
        if (fuelManager == null)
            fuelManager = FindFirstObjectByType<FuelManager>();
        
        if (overtakeCounter == null)
            overtakeCounter = FindFirstObjectByType<OvertakeCounter>();
        
        if (playerController == null)
            playerController = FindFirstObjectByType<PlayerController>();
        
        if (playerHealth == null)
            playerHealth = FindFirstObjectByType<PlayerHealth>();
        
        if (difficultyManager == null)
            difficultyManager = FindFirstObjectByType<DifficultyManager>();
        
        if (playerHealthUI == null)
            playerHealthUI = FindFirstObjectByType<PlayerHealthUI>();

    isInitialized = true;
    // AutoSaveYG initialized (logs removed)
    }

    private void Update()
    {
        if (!isInitialized) return;

        timer += Time.deltaTime;

        if (timer >= saveInterval)
        {
            SaveGameData();
            timer = 0f;
        }
    }

    private void SaveGameData()
    {
        try
        {
            // Сохраняем данные топлива
            if (fuelManager != null)
            {
                YG2.saves.currentFuel = fuelManager.CurrentFuel;
                YG2.saves.maxFuel = fuelManager.MaxFuel;
                // Saving fuel (log removed)
            }

            // Сохраняем счетчик обгонов
            if (overtakeCounter != null)
            {
                YG2.saves.overtakeCount = overtakeCounter.OvertakeCount;
                YG2.saves.UpdateBestScore(overtakeCounter.OvertakeCount);
                // Saving overtakes (log removed)
            }

            // Сохраняем данные игрока
            if (playerController != null)
            {
                YG2.saves.playerSpeed = playerController.ForwardSpeed;
                YG2.saves.playerPosition = playerController.transform.position;
                YG2.saves.currentLane = playerController.CurrentLane;
            }

            // Сохраняем здоровье игрока
            if (playerHealth != null)
            {
                YG2.saves.playerLives = playerHealth.CurrentLives;
                YG2.saves.maxLives = playerHealth.MaxLives;
                // Saving health (log removed)
            }

            // Сохраняем время игры
            YG2.saves.gameTime = Time.time;
            YG2.saves.totalGameTime += Time.deltaTime;
            YG2.saves.lastSaveTime = Time.time;

            // Сохраняем настройки сложности
            if (difficultyManager != null)
            {
                difficultyManager.GetCurrentDifficultySettings(
                    out float minSpawnInterval, out float maxSpawnInterval,
                    out int minCarsPerWave, out int maxCarsPerWave,
                    out int maxCarsPerLane);
                
                YG2.saves.currentMinSpawnInterval = minSpawnInterval;
                YG2.saves.currentMaxSpawnInterval = maxSpawnInterval;
                YG2.saves.currentMinCarsPerWave = minCarsPerWave;
                YG2.saves.currentMaxCarsPerWave = maxCarsPerWave;
                YG2.saves.currentMaxCarsPerLane = maxCarsPerLane;
                YG2.saves.difficultyTimer = difficultyManager.DifficultyTimer;
                
                // Saving difficulty settings (log removed)
            }

            // Выполняем сохранение
            YG2.SaveProgress();
            
            // Autosave completed (log removed)
        }
        catch (System.Exception)
        {
            // Save error (log removed)
        }
    }

    // Метод для принудительного сохранения
    public void ForceSave()
    {
        SaveGameData();
    }

    // Метод для загрузки данных при старте игры
    public void LoadGameData()
    {
        try
        {
            // Checking saves (log removed)
            
            // Проверяем, есть ли валидные сохраненные данные для продолжения игры
            // Если скорость 0 или близка к 0, значит это новая игра после рестарта
            bool hasValidSaveData = YG2.saves.gamesPlayed > 0 && YG2.saves.playerSpeed > 5f && YG2.saves.lastSaveTime > 0;
            
            if (!hasValidSaveData)
            {
                // New game or restart (log removed)
                return;
            }

            // Starting to load saved data (log removed)

            // Восстанавливаем данные топлива
            if (fuelManager != null)
            {
                fuelManager.CurrentFuelValue = YG2.saves.currentFuel;
                fuelManager.MaxFuelValue = YG2.saves.maxFuel;
                // Fuel loaded (log removed)
            }
            else
            {
                // FuelManager not found (log removed)
            }

            // Восстанавливаем счетчик обгонов
            if (overtakeCounter != null)
            {
                overtakeCounter.OvertakeCount = YG2.saves.overtakeCount;
                // Overtakes loaded (log removed)
            }
            else
            {
                // OvertakeCounter not found (log removed)
            }

            // Восстанавливаем данные игрока
            if (playerController != null)
            {
                playerController.ForwardSpeedValue = YG2.saves.playerSpeed;

                // Если есть сохранённая позиция — спавним игрока, но только после того как дорога готова
                if (YG2.saves.playerPosition != Vector3.zero)
                {
                    var roadMgr = FindFirstObjectByType<ImprovedRoadManager>();
                    if (roadMgr != null && !roadMgr.RoadsReady)
                    {
                        // Подписываемся один раз — когда дорога будет готова, спавним игрока через небольшую задержку
                        UnityEngine.Events.UnityAction handler = null;
                        handler = () =>
                        {
                            roadMgr.onRoadsReady.RemoveListener(handler);
                            // Запускаем корутину в этом компоненте, чтобы подождать несколько кадров
                            StartCoroutine(SpawnSavedPositionAfterFrames(YG2.saves.playerPosition, 10));
                        };
                        roadMgr.onRoadsReady.AddListener(handler);
                    }
                    else
                    {
                        // Дорога уже готова — спавним сразу
                        playerController.SpawnAtPosition(YG2.saves.playerPosition);
                    }
                }

                playerController.CurrentLaneValue = YG2.saves.currentLane;
                // Speed and lane loaded (log removed)
            }

            // Восстанавливаем здоровье игрока
            if (playerHealth != null)
            {
                playerHealth.CurrentLivesValue = YG2.saves.playerLives;
                playerHealth.MaxLivesValue = YG2.saves.maxLives;
                // Health loaded (log removed)
            }
            else
            {
                // PlayerHealth not found (log removed)
            }

            // Восстанавливаем настройки сложности
            if (difficultyManager != null)
            {
                difficultyManager.LoadDifficultySettings(
                    YG2.saves.currentMinSpawnInterval, YG2.saves.currentMaxSpawnInterval,
                    YG2.saves.currentMinCarsPerWave, YG2.saves.currentMaxCarsPerWave,
                    YG2.saves.currentMaxCarsPerLane,
                    YG2.saves.difficultyTimer, YG2.saves.overtakeCount);
                
                // Difficulty loaded (log removed)
            }
            else
            {
                // DifficultyManager not found (log removed)
            }

            // Принудительно обновляем UI после загрузки данных
            if (overtakeCounter != null)
            {
                overtakeCounter.ForceUpdateUI();
            }
            
            if (playerHealthUI != null)
            {
                playerHealthUI.ForceUpdateUI();
            }

            // Data successfully loaded (log removed)
        }
        catch (System.Exception)
        {
            // Load error (log removed)
        }
    }

    private System.Collections.IEnumerator SpawnSavedPositionAfterFrames(Vector3 pos, int frames)
    {
        for (int i = 0; i < frames; i++)
            yield return null;

        if (playerController != null)
            playerController.SpawnAtPosition(pos);
    }

    // Метод для сброса данных при новой игре
    public void ResetGameData()
    {
    YG2.saves.ResetGameData();
    YG2.saves.IncrementGamesPlayed();
    YG2.SaveProgress();
    // Game data reset for new game (log removed)
    }

    // Метод для получения статистики
    public void LogGameStats()
    {
    // Log game stats (log removed)
    }
}