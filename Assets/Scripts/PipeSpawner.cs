using UnityEngine;

public class PipeSpawner : MonoBehaviour 
{
    public GameObject pipePrefab;
    public float spawnRate = 1.6f;
    public float heightOffset = 2f;

    private float timer = 0f
;

void Start()
{
    SpawnPipe();
}

void Update()
{
    timer += Time.deltaTime;

    float currentSpawnRate = spawnRate;
    if (DifficultyManager.Instance != null)
    {
        currentSpawnRate = spawnRate * DifficultyManager.Instance.SpawnDelayMultiplier;
    }

    if (timer >= currentSpawnRate)
    {
        SpawnPipe();
        timer = 0f;
        }
    }    

void SpawnPipe()
{
    float minY = transform.position.y - heightOffset;
    float maxY = transform.position.y + heightOffset;

    Vector3 spawnPos = new Vector3 (transform.position.x, Random.Range(minY, maxY), 0);
    Instantiate(pipePrefab, spawnPos, Quaternion.identity);
}
}