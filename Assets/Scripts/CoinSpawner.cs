
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;

    public float spawnInterval = 2f;

    public float minX = -7f;
    public float maxX = 7f;

    public float minZ = -4f;
    public float maxZ = 4f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnCoin), 0f, spawnInterval);
    }

    void SpawnCoin()
    {
        if (coinPrefab == null || (Stage2Game.Instance != null && Stage2Game.Instance.IsGameOver)) return;
        float randomX = Random.Range(minX, maxX);
        float randomZ = Random.Range(minZ, maxZ);

        Vector3 spawnPosition =
            new Vector3(randomX, 0.6f, randomZ);

        Instantiate(coinPrefab, spawnPosition, Quaternion.identity);
    }
}
