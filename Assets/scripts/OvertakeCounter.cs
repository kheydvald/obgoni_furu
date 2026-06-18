using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.Events;

public class OvertakeCounter : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public TrafficSpawner trafficSpawner;

    [Header("Settings")]
    public int animationStep = 10;
    public TextMeshProUGUI scoreText;

    [Header("Audio")]
    public AudioClip overtakeClip; // добавьте поле для звука

    [Header("Level Progress")]
    public int levelTarget = 0; // Цель для текущего уровня

    public int OvertakeCount { get; set; }
    
    // Событие для уведомления об изменении счетчика
    public UnityEvent<int> onOvertakeCountChanged = new UnityEvent<int>();

    private Dictionary<GameObject, bool> carAheadStatus = new Dictionary<GameObject, bool>();
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        if (player == null || trafficSpawner == null) return;

        foreach (var car in trafficSpawner.activeCars)
        {
            if (car == null) continue;

            bool wasAhead = carAheadStatus.ContainsKey(car) ? carAheadStatus[car] : true;
            bool isAhead = car.transform.position.z > player.position.z;

            if (wasAhead && !isAhead)
            {
                AddOvertake();
                if (OvertakeCount % animationStep == 0)
                    AnimateScoreText();
            }

            carAheadStatus[car] = isAhead;
        }

        CleanCarAheadStatus();
    }

    public void AddOvertake()
    {
        OvertakeCount++;
        UpdateScoreText();
        // sound playback disabled
        onOvertakeCountChanged?.Invoke(OvertakeCount);
    }

    void PlayOvertakeSound()
    {
        // intentionally left blank - sound disabled
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
        {
            if (levelTarget > 0)
                scoreText.text = $"{OvertakeCount} / {levelTarget}";
            else
                scoreText.text = OvertakeCount.ToString();
        }
    }
    
    // Публичный метод для принудительного обновления UI
    public void ForceUpdateUI()
    {
        UpdateScoreText();
    }

    void AnimateScoreText()
    {
        if (scoreText != null)
            StartCoroutine(ScaleAnimation(scoreText.transform));
    }

    private System.Collections.IEnumerator ScaleAnimation(Transform target)
    {
        Vector3 originalScale = target.localScale;
        Vector3 targetScale = originalScale * 1.5f;
        float duration = 0.3f;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;
            target.localScale = Vector3.Lerp(originalScale, targetScale, Mathf.Sin(t * Mathf.PI));
            yield return null;
        }

        target.localScale = originalScale;
    }

    private void CleanCarAheadStatus()
    {
        List<GameObject> toRemove = new List<GameObject>();
        foreach (var kvp in carAheadStatus)
        {
            if (kvp.Key == null || !kvp.Key.activeInHierarchy)
                toRemove.Add(kvp.Key);
        }
        foreach (var car in toRemove)
            carAheadStatus.Remove(car);
    }

    public void ResetCounter()
    {
        OvertakeCount = 0;
        UpdateScoreText();
    }
    
    public void SetLevelTarget(int target)
    {
        levelTarget = target;
        UpdateScoreText();
    }
}
