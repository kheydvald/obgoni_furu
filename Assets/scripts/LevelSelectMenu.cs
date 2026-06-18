using UnityEngine;
using UnityEngine.UI;
using TMPro;
using YG;

public class LevelSelectMenu : MonoBehaviour
{
    [Header("Level Buttons")]
    [SerializeField] private Button[] levelButtons = new Button[4];
    [SerializeField] private TextMeshProUGUI[] levelTexts = new TextMeshProUGUI[4];
    [SerializeField] private Image[] levelIcons = new Image[4];

    [Header("Level Settings")]
    [SerializeField] private string[] levelScenes = { "Level1", "Level2", "Level3", "Level4" };
    [SerializeField] private int[] levelTargets = { 1000, 1500, 1700, 2000 };

    [Header("Visual Settings")]
    [SerializeField] private Color unlockedColor = Color.white;
    [SerializeField] private Color lockedColor = Color.gray;
    [SerializeField] private Color completedColor = Color.green;

    private void Start()
    {
        LoadLevelProgress();
        UpdateLevelButtons();
    }

    private void LoadLevelProgress()
    {
        // Загружаем прогресс уровней из сохранений
        for (int i = 0; i < levelButtons.Length; i++)
        {
            if (levelButtons[i] != null)
            {
                int levelIndex = i;
                levelButtons[i].onClick.AddListener(() => LoadLevel(levelIndex));
            }
        }
    }

    private void UpdateLevelButtons()
    {
        for (int i = 0; i < levelButtons.Length; i++)
        {
            bool isUnlocked = YG2.saves.IsLevelUnlocked(i);
            bool isCompleted = YG2.saves.IsLevelCompleted(i);

            if (levelButtons[i] != null)
            {
                levelButtons[i].interactable = isUnlocked;
            }

            if (levelTexts[i] != null)
            {
                if (isCompleted)
                    levelTexts[i].text = $"{i + 1}";
                else if (isUnlocked)
                    levelTexts[i].text = $"{i + 1}";
                else
                    levelTexts[i].text = $"{i + 1}";
            }

            if (levelIcons[i] != null)
            {
                if (isCompleted)
                    levelIcons[i].color = completedColor;
                else if (isUnlocked)
                    levelIcons[i].color = unlockedColor;
                else
                    levelIcons[i].color = lockedColor;
            }
        }
    }

    private void LoadLevel(int levelIndex)
    {
        if (levelIndex >= 0 && levelIndex < levelScenes.Length)
        {
            if (YG2.saves.IsLevelUnlocked(levelIndex))
            {
                // Устанавливаем текущий уровень в LevelManager
                LevelManager levelManager = FindFirstObjectByType<LevelManager>();
                if (levelManager != null)
                {
                    levelManager.SetCurrentLevel(levelIndex + 1);
                }

                // Загружаем сцену уровня
                UnityEngine.SceneManagement.SceneManager.LoadScene(levelScenes[levelIndex]);
            }
        }
    }

    public void RefreshLevelButtons()
    {
        UpdateLevelButtons();
    }
}
