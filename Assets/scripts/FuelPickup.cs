using UnityEngine;
using UnityEngine.UI;

public class FuelPickup : MonoBehaviour
{
    [Tooltip("Сколько топлива добавляет канистра")]
    public float fuelAmount = 25f;

    private void OnTriggerEnter(Collider other)
    {
        FuelManager fuelManager = other.GetComponent<FuelManager>();
        if (fuelManager != null)
        {
            fuelManager.AddFuel(fuelAmount);
            Destroy(gameObject);
        }
    }
}
   
