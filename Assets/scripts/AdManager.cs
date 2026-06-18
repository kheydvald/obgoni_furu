using UnityEngine;
using YG;

public class AdManager : MonoBehaviour
{
    [Header("Настройки рекламы")]
    [Tooltip("Минимальное время в секундах до показа рекламы")]
    public float minTimeBeforeAd = 60f;

    private float gameStartTime;

    private void Start()
    {
        gameStartTime = Time.time;
    }

    public void TryShowInterstitialAd()
    {
        if (Time.time - gameStartTime >= minTimeBeforeAd)
        {
            YG2.InterstitialAdvShow();
        }
    }
}