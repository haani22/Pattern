using UnityEngine;

public class HazardSpawner : MonoBehaviour
{
    public GameObject hazardPrefab;
    public float minSpawnTime = 3.5f;
    public float maxSpawnTime = 6.5f;
    public float minY = -2.5f;
    public float maxY = 2.5f;

    private float timer = 0f;
    private float nextSpawnTime;

    void Start()
    {
        nextSpawnTime = Random.Range(minSpawnTime, maxSpawnTime);
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= nextSpawnTime)
        {
            SpawnHazard();
            timer = 0f;
            nextSpawnTime = Random.Range(minSpawnTime, maxSpawnTime);
        }
    }

    void SpawnHazard()
    {
        float randomY = Random.Range(minY, maxY);
        Vector3 spawnpos = new Vector3 (transform.position.x, randomY, 0f);
        Instantiate(hazardPrefab, spawnpos, Quaternion.identity);
    }
}