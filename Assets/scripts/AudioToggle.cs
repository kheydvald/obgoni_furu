using UnityEngine;
using UnityEngine.UI;

public class AudioToggle : MonoBehaviour
{
    [Header("UI Settings")]
    public Button soundButton;          // Кнопка
    public Image soundIcon;             // Иконка на кнопке
    public Sprite soundOnSprite;        // Спрайт "звук вкл"
    public Sprite soundOffSprite;       // Спрайт "звук выкл"

    [Header("Audio Settings")]
    [Range(0f, 1f)]
    public float defaultVolume = 1f;    // Громкость по умолчанию

    private bool isMuted = false;

    private void Start()
    {
        // Восстанавливаем звук при запуске
        AudioListener.volume = defaultVolume;
        isMuted = false;
        UpdateButtonIcon();

        // Вешаем событие на кнопку
        soundButton.onClick.AddListener(ToggleSound);
    }

    private void ToggleSound()
    {
        isMuted = !isMuted;

        if (isMuted)
        {
            AudioListener.volume = 0f;
        }
        else
        {
            AudioListener.volume = defaultVolume;
        }

        UpdateButtonIcon();
    }

    private void UpdateButtonIcon()
    {
        if (isMuted)
            soundIcon.sprite = soundOffSprite;
        else
            soundIcon.sprite = soundOnSprite;
    }
}
