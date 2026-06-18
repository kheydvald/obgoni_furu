using UnityEngine;
using TMPro;
using System.Collections;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("Ссылки")]
    public PlayerHealth playerHealth;
    public TMP_Text livesText;
    public GameObject gameOverPanel;

    [Header("Анимация масштаба")]
    public float scaleAmount = 1.5f;
    public float scaleDuration = 0.3f;

    private Coroutine scaleCoroutine;

    private void OnEnable()
    {
        playerHealth.onLoseLife.AddListener(UpdateLivesUI);
        playerHealth.onGameOver.AddListener(ShowGameOver);
        UpdateLivesUI();
    }

    private void OnDisable()
    {
        playerHealth.onLoseLife.RemoveListener(UpdateLivesUI);
        playerHealth.onGameOver.RemoveListener(ShowGameOver);
    }

    private void UpdateLivesUI()
    {
        livesText.text = playerHealth.GetCurrentLives().ToString();
        AnimateScale(livesText.gameObject);
    }
    
    // Публичный метод для принудительного обновления UI
    public void ForceUpdateUI()
    {
        UpdateLivesUI();
    }

    private void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
    }

    private void AnimateScale(GameObject target)
    {
        if (scaleCoroutine != null)
            StopCoroutine(scaleCoroutine);

        scaleCoroutine = StartCoroutine(ScalePulse(target));
    }

    private IEnumerator ScalePulse(GameObject target)
    {
        Vector3 originalScale = Vector3.one;
        Vector3 targetScale = Vector3.one * scaleAmount;

        float halfDuration = scaleDuration / 2f;
        float t = 0f;

        // Увеличение
        while (t < halfDuration)
        {
            t += Time.unscaledDeltaTime; // чтобы анимация работала даже при Time.timeScale = 0
            float factor = t / halfDuration;
            target.transform.localScale = Vector3.Lerp(originalScale, targetScale, factor);
            yield return null;
        }

        t = 0f;

        // Уменьшение
        while (t < halfDuration)
        {
            t += Time.unscaledDeltaTime;
            float factor = t / halfDuration;
            target.transform.localScale = Vector3.Lerp(targetScale, originalScale, factor);
            yield return null;
        }

        target.transform.localScale = originalScale;
    }
}
