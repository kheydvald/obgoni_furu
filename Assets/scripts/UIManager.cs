using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using YG;

public class UIManager : MonoBehaviour
{
    [Header("UI Buttons")]
    [SerializeField] private Button continueAdButton;
    [SerializeField] private Button resetButton;

    [Header("UI Panels")]
    [SerializeField] private GameObject gameOverPanel;

    [Header("Game References")]
    [SerializeField] private DifficultyManager difficultyManager;
    [SerializeField] private TrafficSpawner trafficSpawner;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private OvertakeCounter overtakeCounter;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private FuelManager fuelManager;
    [SerializeField] private AutoSaveYG autoSaveYG;

    [Header("Player Settings")]
    [SerializeField] private int maxPlayerLives = 3;

    [Header("Ad Settings")]
    [SerializeField] private string rewardID = "ContinueGame";
    [Header("Ad Manager")]
    [SerializeField] private AdManager adManager;

    private void Start()
    {
        if (continueAdButton != null)
            continueAdButton.onClick.AddListener(OnContinueAdClicked);

        if (resetButton != null)
            resetButton.onClick.AddListener(OnResetClicked);

        if (fuelManager != null)
            fuelManager.onFuelEmpty.AddListener(ShowGameOverPanel);

        // Автоматически находим AutoSaveYG если не назначен
        if (autoSaveYG == null)
            autoSaveYG = FindFirstObjectByType<AutoSaveYG>();
    }

    private void OnContinueAdClicked()
    {
        // YG2.RewardedAdvShow(rewardID, OnAdComplete);
    }

    // private void OnAdComplete()
    // {
    //     // Здесь будет логика восстановления бензина после просмотра рекламы
    // }

    private void OnResetClicked()
    {
        if (adManager != null)
            adManager.TryShowInterstitialAd();

        // Сбрасываем сохранения перед рестартом
        if (autoSaveYG != null)
        {
            autoSaveYG.ResetGameData();
        }
        else
        {
            
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void ShowGameOverPanel()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }
}