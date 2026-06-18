using UnityEngine;

public class FuelPickupAnimation : MonoBehaviour
{
    [Header("Анимация масштаба")]
    public float minScale = 0.8f;
    public float maxScale = 1.2f;
    public float animationSpeed = 2f;

    [Header("Анимация вращения")]
    public float rotationSpeed = 90f; // градусов в секунду

    private Vector3 originalScale;
    private float timer;

    private void Start()
    {
        originalScale = transform.localScale;
    }

    private void Update()
    {
        // Анимация масштаба
        timer += Time.deltaTime * animationSpeed;
        float scale = Mathf.Lerp(minScale, maxScale, (Mathf.Sin(timer) + 1f) / 2f);
        transform.localScale = originalScale * scale;

        // Анимация вращения
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
    }
}