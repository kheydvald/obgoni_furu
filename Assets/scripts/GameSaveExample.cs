using UnityEngine;
using YG;

/// <summary>
/// Пример использования системы сохранений
/// Этот скрипт показывает, как интегрировать сохранения в игровую логику
/// </summary>
public class GameSaveExample : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private AutoSaveYG autoSave;
    [SerializeField] private SaveManager saveManager;

    private void Start()
    {
        // Инициализация системы сохранений
        InitializeSaveSystem();
    }

    private void InitializeSaveSystem()
    {
        // Находим компоненты если не назначены
        if (autoSave == null)
            autoSave = FindFirstObjectByType<AutoSaveYG>();
        
        if (saveManager == null)
            saveManager = SaveManager.Instance;

        // Загружаем данные при старте игры
        if (autoSave != null)
        {
            autoSave.LoadGameData();
        }

        // Показываем статистику
        ShowPlayerStats();
    }

    /// <summary>
    /// Вызывается при начале новой игры
    /// </summary>
    public void StartNewGame()
    {
        if (autoSave != null)
        {
            autoSave.ResetGameData();
        }
        
        if (saveManager != null)
        {
            saveManager.IncrementGamesPlayed();
        }

    // New game started (log removed)
    }

    /// <summary>
    /// Вызывается при завершении игры
    /// </summary>
    public void EndGame()
    {
        // Принудительно сохраняем перед завершением
        if (autoSave != null)
        {
            autoSave.ForceSave();
        }

        // Обновляем статистику
        if (saveManager != null)
        {
            PlayerStats stats = saveManager.GetPlayerStats();
        }
    }

    /// <summary>
    /// Показать статистику игрока
    /// </summary>
    private void ShowPlayerStats()
    {
        if (saveManager != null)
        {
            PlayerStats stats = saveManager.GetPlayerStats();
        }
    }

    /// <summary>
    /// Пример использования сохранений в коде
    /// </summary>
    public void ExampleUsage()
    {
        // Чтение данных
        float currentFuel = YG2.saves.currentFuel;
        int overtakes = YG2.saves.overtakeCount;
        float speed = YG2.saves.playerSpeed;

        

        // Изменение данных
        YG2.saves.overtakeCount += 1;
        YG2.saves.currentFuel -= 5f;

        // Сохранение изменений
        YG2.SaveProgress();
    }

    /// <summary>
    /// Сбросить все сохранения (для тестирования)
    /// </summary>
    [ContextMenu("Reset All Saves")]
    public void ResetAllSaves()
    {
        if (saveManager != null)
        {
            saveManager.ResetSaves();
        }
    }

    /// <summary>
    /// Принудительное сохранение (для тестирования)
    /// </summary>
    [ContextMenu("Force Save")]
    public void ForceSave()
    {
        if (autoSave != null)
        {
            autoSave.ForceSave();
        }
    }

    /// <summary>
    /// Показать статистику (для тестирования)
    /// </summary>
    [ContextMenu("Show Stats")]
    public void ShowStats()
    {
        ShowPlayerStats();
    }
}
