using UnityEngine;

public class RoadSegment : MonoBehaviour
{
    public Transform[] lanes;          // Сюда привязываем Lane0…LaneN
    public Transform[] environmentSpots; // Сюда привязываем TreeLeft, Sign и т.п.

    // Можно добавить метод для спавна окружения
    public void SpawnEnvironment(GameObject[] prefabs)
    {
        foreach (var spot in environmentSpots)
        {
            if (Random.value > 0.5f) // 50% шанс
            {
                int index = Random.Range(0, prefabs.Length);
                Instantiate(prefabs[index], spot.position, spot.rotation, transform);
            }
        }
    }
}
