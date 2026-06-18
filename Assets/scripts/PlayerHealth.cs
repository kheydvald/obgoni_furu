using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    [Header("Настройки жизней")]
    [SerializeField] private int maxLives = 3;
    private int currentLives;

    // Публичные свойства для системы сохранений
    public int CurrentLives => currentLives;
    public int MaxLives => maxLives;
    
    // Публичные свойства для записи
    public int CurrentLivesValue { get => currentLives; set => currentLives = value; }
    public int MaxLivesValue { get => maxLives; set => maxLives = value; }

    [Header("Ссылки")]
    [SerializeField] private PlayerController playerController;

    [Header("UI и события")]
    public UnityEvent onLoseLife = new UnityEvent();
    public UnityEvent onGameOver = new UnityEvent();

    private bool isColliding = false;
    private bool isGameOver = false;

    private void Start()
    {
        currentLives = maxLives;
        if (playerController == null)
            playerController = GetComponent<PlayerController>();
        onLoseLife?.Invoke();
    }

    private void OnDestroy()
    {
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isGameOver) return;
        if (collision.gameObject.CompareTag("Car") && !isColliding)
        {
            isColliding = true;
            TakeDamage(1);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Car"))
            isColliding = false;
    }

    public void TakeDamage(int amount)
    {
        if (isGameOver) return;
        currentLives -= amount;
        currentLives = Mathf.Clamp(currentLives, 0, maxLives);
        onLoseLife?.Invoke();
        if (currentLives <= 0)
        {
            currentLives = 0;
            GameOver();
        }
    }

    public void Heal(int amount)
    {
        if (isGameOver) return;
        currentLives += amount;
        currentLives = Mathf.Clamp(currentLives, 0, maxLives);
        onLoseLife?.Invoke();
    }

    private void GameOver()
    {
        isGameOver = true;
        // Заглушаем все звуки при смерти игрока
        AudioListener.volume = 0f;
        Time.timeScale = 0f;
        if (playerController != null)
            playerController.SetGameOver();
        onGameOver.Invoke();
    }

    // public void ContinueGame(int additionalLives = 1)
    // {
    //     // Здесь будет логика восстановления бензина
    // }

    public int GetCurrentLives() => currentLives;
    public int GetMaxLives() => maxLives;
    public bool IsGameOver() => isGameOver;
}