using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject obstaclePrefab;

    public float startSpawnRate = 1.5f;
    public float minSpawnRate = 0.4f;
    public float spawnRateDecrease = 0.5f;
    public float spawnRangeX = 4f;

    private float currentSpawnRate;

    void Start()
    {
        currentSpawnRate = startSpawnRate;
        InvokeRepeating(nameof(SpawnObstacle), 1f, currentSpawnRate);
        InvokeRepeating(nameof(IncreaseDifficulty), 5f, 5f);
    }

    void SpawnObstacle()
    {
        float x = Random.Range(-spawnRangeX, spawnRangeX);
        Vector3 spawnPos = new Vector3(x, 6f, 0f);
        Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);
    }

    void IncreaseDifficulty()
    {
        currentSpawnRate = Mathf.Max(minSpawnRate, currentSpawnRate - spawnRateDecrease);

        CancelInvoke(nameof(SpawnObstacle));
        InvokeRepeating(nameof(SpawnObstacle), 0f, currentSpawnRate);
    }
}