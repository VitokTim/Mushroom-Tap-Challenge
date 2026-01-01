using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Списки грибов")]
    public GameObject[] goodMushrooms;  // массив хороших грибов
    public GameObject[] badMushrooms;   // массив плохих грибов

    [Header("Настройки спавна")]
    public float spawnInterval = 1.2f;
    public float spawnRangeX = 2.5f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnMushroom), 1f, spawnInterval);
    }

    void SpawnMushroom()
    {
        if (GameManager.Instance.isGameOver) return;

        // Определяем, хороший или плохой гриб
        bool spawnGood = Random.value > 0.5f; // 50% хорошие, 50% плохие
        GameObject prefab;

        if (spawnGood)
        {
            // Выбираем случайный гриб из goodMushrooms
            int randomIndex = Random.Range(0, goodMushrooms.Length);
            prefab = goodMushrooms[randomIndex];
        }
        else
        {
            // Выбираем случайный гриб из badMushrooms
            int randomIndex = Random.Range(0, badMushrooms.Length);
            prefab = badMushrooms[randomIndex];
        }

        // Случайная позиция по X
        float xPos = Random.Range(-spawnRangeX, spawnRangeX);
        Vector3 spawnPos = new Vector3(xPos, transform.position.y, 0);

        // Создаём гриб
        Instantiate(prefab, spawnPos, Quaternion.identity);
    }
}
