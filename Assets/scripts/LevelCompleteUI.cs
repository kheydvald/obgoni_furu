using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System.Collections;

public class LevelCompleteUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private Button nextLevelButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private TextMeshProUGUI levelCompleteText;
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Final Level Completion")]
    [SerializeField] private GameObject finalCompletionImage; // ← новое поле

    [Header("Next Level Button Scale")]
    public float nextLevelButtonScaleMin = 0.9f;
    public float nextLevelButtonScaleMax = 1.1f;
    public float nextLevelButtonScaleSpeed = 2f;

    private Coroutine pulseCoroutine;

    private void Start()
    {
        // Автопоиск
        levelCompletePanel ??= GameObject.Find("LevelCompletePanel");
        nextLevelButton ??= GameObject.Find("NextLevelButton")?.GetComponent<Button>();
        mainMenuButton ??= GameObject.Find("MainMenuButton")?.GetComponent<Button>();

        if (nextLevelButton != null)
            nextLevelButton.onClick.AddListener(OnNextLevelClicked);
        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(OnMainMenuClicked);

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);

        // EventSystem
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            DontDestroyOnLoad(es);
        }
    }

    public void ShowLevelComplete(int currentLevel, int score)
    {
        // 🎯 Если уровень 4 — показываем финальную картинку и уходим в меню через 5 сек
        if (currentLevel == 4)
        {
            // Final level: show final image (log removed)

            // Скрываем обычную панель
            if (levelCompletePanel != null)
                levelCompletePanel.SetActive(false);

            // Показываем финальную картинку
            if (finalCompletionImage != null)
                finalCompletionImage.SetActive(true);

            // Через 5 секунд — в меню
            StartCoroutine(GoToMainMenuAfterDelay(5f));
            return;
        }

        // Обычное поведение для уровней 1–3
        if (levelCompletePanel != null)
        {
            var canvas = levelCompletePanel.GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                canvas.enabled = true;
                if (!canvas.overrideSorting) canvas.overrideSorting = true;
                if (canvas.sortingOrder < 32760) canvas.sortingOrder = 32760;
                if (canvas.GetComponent<GraphicRaycaster>() == null)
                    canvas.gameObject.AddComponent<GraphicRaycaster>();
            }

            var cg = levelCompletePanel.GetComponent<CanvasGroup>() ?? levelCompletePanel.AddComponent<CanvasGroup>();
            cg.alpha = 1f;
            cg.interactable = true;
            cg.blocksRaycasts = true;

            levelCompletePanel.SetActive(true);
            levelCompletePanel.transform.SetAsLastSibling();

            levelCompleteText?.SetText($"Уровень {currentLevel} пройден!");
            scoreText?.SetText($"Счет: {score}");

            bool hasNextLevel = currentLevel < 4;
            if (nextLevelButton != null)
            {
                nextLevelButton.gameObject.SetActive(hasNextLevel);
                nextLevelButton.interactable = hasNextLevel;

                if (hasNextLevel)
                {
                    if (pulseCoroutine != null) StopCoroutine(pulseCoroutine);
                    pulseCoroutine = StartCoroutine(PulseNextLevelButton());
                }
            }
        }
    }

    private IEnumerator PulseNextLevelButton()
    {
        if (nextLevelButton == null) yield break;

        Vector3 startScale = Vector3.one * nextLevelButtonScaleMin;
        Vector3 endScale = Vector3.one * nextLevelButtonScaleMax;

        while (nextLevelButton != null && nextLevelButton.gameObject.activeInHierarchy)
        {
            float t = Mathf.PingPong(Time.time * nextLevelButtonScaleSpeed, 1f);
            nextLevelButton.transform.localScale = Vector3.Lerp(startScale, endScale, t);
            yield return null;
        }
    }

    private void OnNextLevelClicked()
    {
        LevelManager.Instance?.GoToNextLevel();
    }

    private void OnMainMenuClicked()
    {
        LevelManager.Instance?.GoToMainMenu();
    }

    public void HideLevelComplete()
    {
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);

        if (finalCompletionImage != null)
            finalCompletionImage.SetActive(false);

        if (pulseCoroutine != null)
        {
            StopCoroutine(pulseCoroutine);
            pulseCoroutine = null;
        }
    }

    private IEnumerator GoToMainMenuAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (finalCompletionImage != null)
            finalCompletionImage.SetActive(false);

        LevelManager.Instance?.GoToMainMenu();
    }
}