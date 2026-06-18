using UnityEngine;
using UnityEngine.Events;

public class FuelManager : MonoBehaviour
{
    [Header("Настройки топлива")]
    [Tooltip("Максимальный уровень топлива")]
    public float maxFuel = 100f;
    [Tooltip("Скорость расхода топлива (единиц в секунду)")]
    public float fuelConsumptionRate = 5f;
    [Tooltip("Событие при окончании топлива")]
    public UnityEvent onFuelEmpty;

    [Header("UI")]
    public FuelUI fuelUI;

    private float currentFuel;
    private bool isEmpty = false;

    public float CurrentFuel => currentFuel;
    public float MaxFuel => maxFuel;
    
    // Публичные свойства для системы сохранений
    public float CurrentFuelValue { get => currentFuel; set => currentFuel = value; }
    public float MaxFuelValue { get => maxFuel; set => maxFuel = value; }

    private void Start()
    {
        currentFuel = maxFuel;
        UpdateUI();
    }

    private void Update()
    {
        if (isEmpty) return;

        currentFuel -= fuelConsumptionRate * Time.deltaTime;
        currentFuel = Mathf.Clamp(currentFuel, 0, maxFuel);

        UpdateUI();

        if (currentFuel <= 0 && !isEmpty)
        {
            isEmpty = true;
            onFuelEmpty?.Invoke();
        }
    }

    public void AddFuel(float amount)
    {
        currentFuel = Mathf.Clamp(currentFuel + amount, 0, maxFuel);
        isEmpty = false;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (fuelUI != null)
            fuelUI.SetFuel(currentFuel, maxFuel);
    }

    public void ResetFuel()
    {
        currentFuel = maxFuel;
        isEmpty = false;
        UpdateUI();
    }
}