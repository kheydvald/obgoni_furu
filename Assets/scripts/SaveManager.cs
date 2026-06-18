using UnityEngine;
using YG;

/// <summary>
/// Менеджер сохранений для интеграции с Яндекс Играми
/// Предоставляет удобные методы для работы с сохранениями
/// </summary>
public class SaveManager : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private bool enableDebugLogs = true;
    
    private static SaveManager instance;
    public static SaveManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<SaveManager>();
                if (instance == null)
                {
                    GameObject go = new GameObject("SaveManager");
                    instance = go.AddComponent<SaveManager>();
                    DontDestroyOnLoad(go);
                }
            }
            return instance;
        }
    }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Сохранить текущее состояние игры
    /// </summary>
    public void SaveGame()
    {
        try
        {
            YG2.SaveProgress();
            
        }
        catch (System.Exception)
        {
            // Save error (log removed)
        }
    }

    /// <summary>
    /// Загрузить сохранение
    /// </summary>
    public void LoadGame()
    {
        try
        {
            // Загрузка происходит автоматически при инициализации YG2
            // Принудительная загрузка не требуется
            
        }
        catch (System.Exception)
        {
            // Load error (log removed)
        }
    }

    /// <summary>
    /// Сбросить все сохранения
    /// </summary>
    public void ResetSaves()
    {
        try
        {
            YG2.saves = new SavesYG();
            YG2.SaveProgress();
            
        }
    catch (System.Exception)
    {
            
    }
    }

    /// <summary>
    /// Получить статистику игрока
    /// </summary>
    public PlayerStats GetPlayerStats()
    {
        return new PlayerStats
        {
            bestScore = YG2.saves.bestOvertakeScore,
            gamesPlayed = YG2.saves.gamesPlayed,
            totalPlayTime = YG2.saves.totalGameTime,
            lastSaveTime = YG2.saves.lastSaveTime
        };
    }

    /// <summary>
    /// Обновить лучший счет
    /// </summary>
    public void UpdateBestScore(int newScore)
    {
        YG2.saves.UpdateBestScore(newScore);
        SaveGame();
    }

    /// <summary>
    /// Увеличить счетчик игр
    /// </summary>
    public void IncrementGamesPlayed()
    {
        YG2.saves.IncrementGamesPlayed();
        SaveGame();
    }

    /// <summary>
    /// Проверить, есть ли сохранения
    /// </summary>
    public bool HasSaves()
    {
        return YG2.saves.gamesPlayed > 0 || YG2.saves.totalGameTime > 0;
    }

    /// <summary>
    /// Получить время последнего сохранения в читаемом формате
    /// </summary>
    public string GetLastSaveTimeString()
    {
        if (YG2.saves.lastSaveTime == 0)
            return "Никогда";
        
        System.DateTime lastSave = System.DateTime.FromBinary((long)YG2.saves.lastSaveTime);
        return lastSave.ToString("dd.MM.yyyy HH:mm");
    }
}

/// <summary>
/// Структура для хранения статистики игрока
/// </summary>
[System.Serializable]
public struct PlayerStats
{
    public int bestScore;
    public int gamesPlayed;
    public float totalPlayTime;
    public float lastSaveTime;
}
