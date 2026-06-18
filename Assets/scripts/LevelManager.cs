using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using YG;

[System.Serializable]
public class LevelData
{
    public int levelNumber;
    public int requiredOvertakes;
    public bool isUnlocked;
    public bool isCompleted;
    public string sceneName;
}

public class LevelManager : MonoBehaviour
{
    [Header("Level Settings")]
    [SerializeField] private LevelData[] levels = new LevelData[]
    {
        new LevelData { levelNumber = 1, requiredOvertakes = 700, isUnlocked = true, sceneName = "Level1" },
        new LevelData { levelNumber = 2, requiredOvertakes = 1000, isUnlocked = false, sceneName = "Level2" },
        new LevelData { levelNumber = 3, requiredOvertakes = 1000, isUnlocked = false, sceneName = "Level3" },
        new LevelData { levelNumber = 4, requiredOvertakes = 1500, isUnlocked = false, sceneName = "Level4" }
    };

    [Header("UI References")]
    [SerializeField] private Button nextLevelButton;
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private LevelCompleteUI levelCompleteUI;

    [Header("Game References")]
    [SerializeField] private OvertakeCounter overtakeCounter;

    private int currentLevel = 1;
    private bool levelCompleted = false;
    private bool levelCompleteUIShown = false;
    private ImprovedRoadManager roadManager;

    public static LevelManager Instance { get; private set; }

    // 🔒 Защита от "зомби"-синглтона в редакторе
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void ResetSingleton()
    {
        Instance = null;
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        LoadLevelProgress();
        UpdateLevelUI();
        SceneManager.sceneLoaded += OnSceneLoaded;
        RebindSceneReferences();
    // LevelManager start (logs removed)
    }

    private void OnEnable()
    {
        if (overtakeCounter != null)
            overtakeCounter.onOvertakeCountChanged.AddListener(CheckLevelCompletion);
    }

    private void OnDisable()
    {
        if (overtakeCounter != null)
            overtakeCounter.onOvertakeCountChanged.RemoveListener(CheckLevelCompletion);
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void CheckLevelCompletion(int currentOvertakes)
    {
    // onOvertakeCountChanged (log removed)
        //EvaluateLevelProgress();
    }

    private void CompleteLevel()
    {
        levelCompleted = true;
    // CompleteLevel: level marked completed (log removed)
        
        LevelData currentLevelData = GetCurrentLevelData();
        if (currentLevelData != null)
        {
            currentLevelData.isCompleted = true;
            
            // Разблокируем следующий уровень (по индексу)
            int currentIndex = GetLevelIndex(currentLevel);
            if (currentIndex >= 0 && currentIndex + 1 < levels.Length)
            {
                levels[currentIndex + 1].isUnlocked = true;
            }
        }

        SaveLevelProgress();
        ShowLevelCompleteUI();
        levelCompleteUIShown = true;
    }

    private void ShowLevelCompleteUI()
    {
        bool hasNextLevel = GetLevelIndex(currentLevel) + 1 < levels.Length;
        if (levelCompleteUI != null)
        {
            // ShowLevelCompleteUI via LevelCompleteUI (log removed)
            levelCompleteUI.ShowLevelComplete(currentLevel, overtakeCounter?.OvertakeCount ?? 0);
        }
        else if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
            if (nextLevelButton != null)
                nextLevelButton.gameObject.SetActive(hasNextLevel);
        }
        else
        {
            // ShowLevelCompleteUI fallback → auto next level (log removed)
            if (hasNextLevel)
                GoToNextLevel();
        }
        levelCompleteUIShown = true;
    }

    // ✅ ИСПРАВЛЕНО: надёжный переход по индексу
    public void GoToNextLevel()
    {
        int currentIndex = GetLevelIndex(currentLevel);
        if (currentIndex < 0 || currentIndex + 1 >= levels.Length)
        {
            
            return;
        }

        LevelData nextLevel = levels[currentIndex + 1];
        currentLevel = nextLevel.levelNumber; // обновляем ДО загрузки
        levelCompleted = false;

    // Loading next level (log removed)

        Time.timeScale = 1f;
        SceneManager.LoadScene(nextLevel.sceneName);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    private LevelData GetCurrentLevelData()
    {
        return GetLevelData(currentLevel);
    }

    public LevelData GetLevelData(int levelNumber)
    {
        foreach (var level in levels)
        {
            if (level.levelNumber == levelNumber)
                return level;
        }
        return null;
    }

    // ✅ Вспомогательный метод: получение индекса уровня
    private int GetLevelIndex(int levelNumber)
    {
        for (int i = 0; i < levels.Length; i++)
        {
            if (levels[i].levelNumber == levelNumber)
                return i;
        }
        return -1;
    }

    public int GetCurrentLevel() => currentLevel;
    public int GetRequiredOvertakes() => GetCurrentLevelData()?.requiredOvertakes ?? 0;

    private int GetRequiredOvertakesForCurrentScene()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        foreach (var level in levels)
        {
            if (!string.IsNullOrEmpty(level.sceneName) && level.sceneName == sceneName)
                return level.requiredOvertakes;
        }
        return GetRequiredOvertakes();
    }

    // ⚠️ ВАЖНО: SyncCurrentLevelFromScene вызывается ТОЛЬКО при первом входе в уровень,
    // но НЕ при переходе через GoToNextLevel (потому что currentLevel уже правильный)
    private void SyncCurrentLevelFromScene()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        foreach (var level in levels)
        {
            if (!string.IsNullOrEmpty(level.sceneName) && level.sceneName == sceneName)
            {
                // Обновляем currentLevel, только если он не соответствует сцене
                if (currentLevel != level.levelNumber)
                {
                    // Syncing currentLevel from scene (log removed)
                    currentLevel = level.levelNumber;
                }
                return;
            }
        }
    }

    private void UpdateLevelUI()
    {
        if (overtakeCounter != null)
        {
            overtakeCounter.SetLevelTarget(GetRequiredOvertakes());
        }
    }

    private void SaveLevelProgress()
    {
        for (int i = 0; i < levels.Length; i++)
        {
            YG2.saves.SetLevelUnlocked(i, levels[i].isUnlocked);
            YG2.saves.SetLevelCompleted(i, levels[i].isCompleted);
        }
        YG2.SaveProgress();
    }

    private void LoadLevelProgress()
    {
        for (int i = 0; i < levels.Length; i++)
        {
            levels[i].isUnlocked = YG2.saves.IsLevelUnlocked(i);
            levels[i].isCompleted = YG2.saves.IsLevelCompleted(i);
        }
        // После загрузки прогресса — синхронизируем currentLevel с активной сценой
        SyncCurrentLevelFromScene();
    }

    public void SetCurrentLevel(int level)
    {
        currentLevel = level;
        levelCompleted = false;
        UpdateLevelUI();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1f;
        YG2.saves.overtakeCount = 0;
        YG2.SaveProgress();

        // Синхронизируем уровень с загруженной сценой (например, при входе из меню)
        SyncCurrentLevelFromScene();

        RebindSceneReferences();
    // OnSceneLoaded (log removed)
    }

    private void RebindSceneReferences()
    {
        levelCompleted = false;
        levelCompleteUIShown = false;

        var foundCounter = FindFirstObjectByType<OvertakeCounter>();
        if (overtakeCounter != null && overtakeCounter != foundCounter)
        {
            overtakeCounter.onOvertakeCountChanged.RemoveListener(CheckLevelCompletion);
        }
        overtakeCounter = foundCounter;

        if (overtakeCounter != null)
        {
            overtakeCounter.SetLevelTarget(GetRequiredOvertakesForCurrentScene());
            overtakeCounter.ResetCounter();
            StartCoroutine(DelayedResetOvertake());
            overtakeCounter.onOvertakeCountChanged.AddListener(CheckLevelCompletion);
            // Rebind → counter bound (log removed)
        }

        if (levelCompleteUI == null)
            levelCompleteUI = FindFirstObjectByType<LevelCompleteUI>();

        if (levelCompletePanel == null)
        {
            var panelObj = GameObject.Find("LevelCompletePanel");
            if (panelObj != null)
                levelCompletePanel = panelObj;
        }
        else
        {
            if (levelCompletePanel.activeSelf)
                levelCompletePanel.SetActive(false);
        }

        if (nextLevelButton == null)
        {
            var btnObj = GameObject.Find("NextLevelButton");
            if (btnObj != null)
                nextLevelButton = btnObj.GetComponent<Button>();
        }

        EvaluateLevelProgress();

        // RoadManager hookup: subscribe to OnRoadsReady so we spawn player only after roads are initialized
        if (roadManager != null)
        {
            // unsubscribe previous to avoid duplicate listeners
            roadManager.onRoadsReady.RemoveListener(OnRoadsReady_Handler);
        }

        roadManager = FindFirstObjectByType<ImprovedRoadManager>();
        if (roadManager != null)
        {
            roadManager.onRoadsReady.AddListener(OnRoadsReady_Handler);
            // If roads are already ready (RoadManager started earlier), spawn immediately
            if (roadManager.RoadsReady)
            {
                var pcImmediate = FindFirstObjectByType<PlayerController>();
                if (pcImmediate != null)
                    pcImmediate.ResetPlayer();
            }
        }

    }

    private IEnumerator DelayedResetOvertake()
    {
        yield return null;
        if (overtakeCounter != null)
        {
            overtakeCounter.ResetCounter();
            YG2.saves.overtakeCount = 0;
            YG2.SaveProgress();
            // DelayedResetOvertake → counter reset to 0 (log removed)
        }
    }

    private System.Collections.IEnumerator SpawnPlayerNextFrame(PlayerController pc, int frames = 1)
    {
        // Ждём несколько кадров (по умолчанию 1), чтобы другие объекты (дорога, спавнеры) успели выполнить Start()
        for (int i = 0; i < frames; i++)
            yield return null;

        if (pc != null)
        {
            pc.ResetPlayer();
        }
    }

    private void OnRoadsReady_Handler()
    {
        var pc = FindFirstObjectByType<PlayerController>();
        if (pc != null && !pc.IsSpawned)
            StartCoroutine(SpawnPlayerNextFrame(pc, 10)); // wait 10 frames after roads ready
    }

    private void Update()
    {
        EvaluateLevelProgress();
    }

    private void EvaluateLevelProgress()
    {
        if (overtakeCounter == null) return;

        var level = GetCurrentLevelData();
        if (level == null) return;

        int target = GetRequiredOvertakesForCurrentScene();
        if (overtakeCounter.OvertakeCount >= target)
        {
            // Target reached (log removed)

            if (!level.isCompleted)
            {
                CompleteLevel();
                return;
            }

            bool panelVisible = levelCompletePanel != null && levelCompletePanel.activeSelf;
            if (!panelVisible)
            {
                ShowLevelCompleteUI();
            }
        }
    }
}