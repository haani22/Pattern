using UnityEngine;
using System.Collections;
public class HazardSpawner : MonoBehaviour
{
    public GameObject hazardPrefab;
    public float minSpawnTime = 3.5f;
    public float maxSpawnTime = 6.5f;
    public float minY = -2.5f;
    public float maxY = 2.5f;
    public GameObject warningPrefab;
    public float fastChance = 0.4f;
    public float fastSpeed = 11f;
    public float warningX = 7.5f;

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
        if (Random.value < fastChance)
        {
            StartCoroutine(SpawnFastHazard(randomY));
        }
        else
        {
        Vector3 spawnpos = new Vector3 (transform.position.x, randomY, 0f);
        Instantiate(hazardPrefab, spawnpos, Quaternion.identity);
        }
    }
    IEnumerator SpawnFastHazard(float ypos)
    {
        GameObject warn = null;
        if (warningPrefab !=null)
        {
            Vector3 warnPos = new Vector3(warningX, ypos, 0f);
            warn = Instantiate(warningPrefab, warnPos, Quaternion.identity);
        }

        for (int i = 0; i < 4; i++)
        {
            yield return new WaitForSeconds(0.2f);
        if (warn != null) warn.SetActive(!warn.activeSelf);
        }
        if (warn != null) Destroy(warn);

        Vector3 spawnpos = new Vector3(transform.position.x, ypos, 0f);
        GameObject bomb = Instantiate(hazardPrefab, spawnpos, Quaternion.identity);
        bomb.GetComponent<FlyingHazard>().speed = fastSpeed;
        }
}