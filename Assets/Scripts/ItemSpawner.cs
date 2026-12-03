using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    public GameObject coinPrefab;
    public GameObject shieldPrefab;
    public float shieldChance = 0.25f;
    public float spawnInterval = 2.5f;
    public float minY = -2.5f;
    public float maxY = 2.5f;

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnItem();
            timer = 0f;
        }
    }

    void SpawnItem()
    {
        float randomY = Random.Range(minY, maxY);
        Vector3 spawnPos = new Vector3(transform.position.x, randomY, 0f);
        if (shieldPrefab != null && Random.value < shieldChance)
        {
            Instantiate(shieldPrefab, spawnPos, Quaternion.identity);
        }
        else
        {
        Instantiate(coinPrefab, spawnPos, Quaternion.identity);
        }
    }
}